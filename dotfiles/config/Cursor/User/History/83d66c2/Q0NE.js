import fs from 'fs';
import { MarkovPredictor } from './predictor.js';

const FILE = process.env.FILE || './data/history.jsonl';
const ORDER = Number(process.env.ORDER ?? 4);
const LAPLACE = Number(process.env.LAPLACE ?? 1);

const PAYOUT_RB = Number(process.env.PAYOUT_RB ?? 2);
const PAYOUT_WHITE = Number(process.env.PAYOUT_WHITE ?? 14);

const BASE_STAKE = Number(process.env.BASE_STAKE ?? 1);
const GALE = Number(process.env.GALE ?? 0);
const GALE_MULT = Number(process.env.GALE_MULT ?? 2);

// Tuning objectives
const MIN_SIGNALS = Number(process.env.MIN_SIGNALS ?? 1000); // avoid "never bet" configs
const DD_PENALTY = Number(process.env.DD_PENALTY ?? 0.15); // penalty per drawdown unit

function readLocalHistory(file) {
  const lines = fs.readFileSync(file, 'utf8').split('\n').filter(Boolean);
  const colors = [];
  for (const line of lines) {
    try {
      const obj = JSON.parse(line);
      const c = obj?.color;
      if (c === 0 || c === 1 || c === 2) colors.push(String(c));
      else if (c === 'white') colors.push('0');
      else if (c === 'red') colors.push('1');
      else if (c === 'black') colors.push('2');
    } catch { }
  }
  return colors;
}

function profitForOutcome({ betColor, actualColor, stake }) {
  const b = String(betColor);
  const a = String(actualColor);
  if (b === a) {
    if (b === '0') return stake * (PAYOUT_WHITE - 1);
    return stake * (PAYOUT_RB - 1);
  }
  return -stake;
}

function simulate({ history, minSample, minConf, ignoreWhite }) {
  let profit = 0;
  let peak = 0;
  let maxDrawdown = 0;

  let signals = 0;
  let wins = 0;
  let losses = 0;
  let totalBets = 0;

  for (let i = ORDER; i < history.length - 1; i++) {
    const train = history.slice(0, i);
    const ctx = history.slice(i - ORDER, i);

    const predictor = new MarkovPredictor({ order: ORDER, laplace: LAPLACE });
    predictor.ingestHistory(train);
    const pred = predictor.predictBest(ctx, { minSampleSize: 0 });

    const passes =
      pred.sampleSize >= minSample &&
      pred.confidence >= minConf &&
      (!ignoreWhite || pred.bestColor !== '0');
    if (!passes) continue;

    signals++;
    const betColor = pred.bestColor;

    let stake = BASE_STAKE;
    let wonThisSignal = false;
    for (let attempt = 0; attempt <= GALE; attempt++) {
      const idx = i + 1 + attempt;
      if (idx >= history.length) break;

      const actual = history[idx];
      const p = profitForOutcome({ betColor, actualColor: actual, stake });
      profit += p;
      totalBets++;

      if (profit > peak) peak = profit;
      const dd = peak - profit;
      if (dd > maxDrawdown) maxDrawdown = dd;

      if (p > 0) {
        wonThisSignal = true;
        break;
      }
      stake *= GALE_MULT;
    }

    if (wonThisSignal) wins++;
    else losses++;

    if (GALE > 0) i += GALE;
  }

  const acc = signals ? wins / signals : 0;
  const coverage = (history.length - ORDER - 1) > 0 ? signals / (history.length - ORDER - 1) : 0;
  const score = profit - DD_PENALTY * maxDrawdown;

  return {
    minSample,
    minConf,
    ignoreWhite,
    profit,
    maxDrawdown,
    score,
    signals,
    totalBets,
    wins,
    losses,
    acc,
    coverage,
  };
}

function main() {
  const history = readLocalHistory(FILE);
  if (history.length < ORDER + 200) {
    console.log(`Need more data in ${FILE}. Parsed colors: ${history.length}`);
    process.exit(1);
  }

  const minSamples = [10, 15, 20, 25, 30, 35, 40, 50];
  const minConfs = [0.05, 0.08, 0.10, 0.12, 0.15, 0.18, 0.20, 0.25];
  const ignoreWhites = [true, false];

  let best = null;
  const all = [];

  for (const ignoreWhite of ignoreWhites) {
    for (const minSample of minSamples) {
      for (const minConf of minConfs) {
        const r = simulate({ history, minSample, minConf, ignoreWhite });
        if (r.signals < MIN_SIGNALS) continue;
        all.push(r);
        if (!best || r.score > best.score) best = r;
      }
    }
  }

  all.sort((a, b) => b.score - a.score);

  console.log(`File: ${FILE}`);
  console.log(`History size: ${history.length}`);
  console.log(`Tuning: MIN_SIGNALS>=${MIN_SIGNALS} DD_PENALTY=${DD_PENALTY}`);
  console.log(`Bet: base=${BASE_STAKE} GALE=${GALE} mult=${GALE_MULT} payouts RB=${PAYOUT_RB}x W=${PAYOUT_WHITE}x`);
  console.log('');

  if (!best) {
    console.log('No configuration met MIN_SIGNALS. Try lowering MIN_SIGNALS or collecting more data.');
    process.exit(1);
  }

  console.log('BEST (profit - penalty*drawdown):');
  console.log(
    `MIN_SAMPLE=${best.minSample} MIN_CONF=${best.minConf} IGNORE_WHITE=${best.ignoreWhite ? 1 : 0}`
  );
  console.log(
    `profit=${best.profit.toFixed(2)}u  maxDD=${best.maxDrawdown.toFixed(2)}u  score=${best.score.toFixed(2)}`
  );
  console.log(
    `signals=${best.signals} coverage=${(best.coverage * 100).toFixed(2)}% acc=${(best.acc * 100).toFixed(2)}%`
  );

  console.log('');
  console.log('Top 5:');
  for (const r of all.slice(0, 5)) {
    console.log(
      `MIN_SAMPLE=${r.minSample} MIN_CONF=${r.minConf} IW=${r.ignoreWhite ? 1 : 0} ` +
      `profit=${r.profit.toFixed(2)}u dd=${r.maxDrawdown.toFixed(0)} ` +
      `signals=${r.signals} acc=${(r.acc * 100).toFixed(1)}% score=${r.score.toFixed(2)}`
    );
  }
}

main();

