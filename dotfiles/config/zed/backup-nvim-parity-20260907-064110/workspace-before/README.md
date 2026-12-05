# Migração Neovim → Zed

Este diretório é a versão rastreável da configuração do Zed gerada a partir desta
configuração do Neovim. Os arquivos de uso real ficam em `~/.config/zed`.

## O que foi preservado

- Vim mode com `<Space>` como leader e `jk` para voltar ao modo normal.
- `Ctrl-h/j/k/l` entre painéis, `Ctrl-t` no terminal e splits com `<Space>-` e
  `<Space>|`.
- `Shift-h/l`, `[b` e `]b` para buffers/tabs.
- Telescope convertido para File Finder, Project Search, Buffer Search, Outline,
  Project Symbols e Diagnostics nativos.
- LSP, completion, diagnostics inline, inlay hints e code actions nativos.
- Formatação ao salvar com Stylua, shfmt, Prettier, gopls, rust-analyzer,
  Roslyn e xmlformat.
- Markdown formatado ao salvar, com prosa quebrada em aproximadamente 120
  caracteres.
- Configuração avançada de gopls, rust-analyzer/Clippy, Roslyn, Pyright, YAML e
  Tailwind.
- Schema do sqlc v2 aplicado a `sqlc.yml`, `sqlc.yaml` e variantes
  `*.sqlc.yml`/`*.sqlc.yaml`.
- Git hunks, terminal, debug, folds, surround, Sneak e movimentação de linhas.
- Tema, fontes, ícones e configuração de Agent já existentes no Zed.

## Extensões recomendadas

Abra `zed: extensions` e instale, conforme as linguagens que usa:

- Moonlight, Symbols Icon Theme
- C#, Vue, Lua, XML, SQL, Elixir, Emmet
- Dockerfile, Biome (opcional)

Go, Rust, JavaScript, TypeScript, HTML, CSS, JSON, YAML, Python e Markdown têm
suporte nativo ou são oferecidos diretamente pelo Zed.

Os executáveis externos usados pelos formatadores precisam estar no `PATH`:
`stylua`, `shfmt`, `prettier` e `xmlformat`. Go e Rust formatam pelo language
server. Para C#, a configuração usa o Roslyn padrão da extensão.

## Diferenças inevitáveis

- Plugins Lua não rodam dentro do Zed. Telescope, Trouble, Gitsigns, Flash,
  Which-key, Treesitter e DAP foram substituídos pelos equivalentes nativos.
- O template C# do Neovim detecta o nome/caminho do arquivo e monta namespace e
  tipo automaticamente. O Zed usa snippets, portanto a escolha é feita pelo
  prefixo (`class`, `interface`, `controller`, `record`, etc.).
- Debug nativo cobre Go e Rust. O Zed ainda não oferece um adaptador C# nativo;
  para esse caso, mantenha o Neovim/netcoredbg ou use uma extensão quando houver
  uma compatível.
- Não há equivalência direta para Venn, Visual Multi, Obsidian/Pastify e
  o tradutor Lua. O editor ainda cobre edição Markdown, multi-cursor, preview e
  tarefas, mas o fluxo não é idêntico.

## Atalhos centrais

| Atalho | Ação |
| --- | --- |
| `<Space><Space>` / `<Space>ff` | localizar arquivo |
| `<Space>/` / `<Space>sg` | buscar no projeto |
| `<Space>ss` / `<Space>sS` | símbolos do arquivo/projeto |
| `<Space>e` | abrir/focar ou fechar o explorer, mesmo sem arquivo aberto |
| `Alt-i` / `<Space>a` | abrir ou fechar o painel de Agent/Chat |
| `<Space>r` / `<Space>ul` | mostrar ou ocultar os números de linha |
| `<Space>cf` | formatar |
| `<Space>ca` / `Ctrl-.` | code action |
| `<Space>cr` | renomear símbolo |
| `Ctrl-Enter` / `gd` | ir à definição |
| `Ctrl-Shift-m` | abrir preview Markdown ao lado |
| `j/k`, `Ctrl-d/u`, `gg/G`, `q` no preview | navegar como Vim e fechar |
| `gr` | referências |
| `[d` / `]d` | diagnóstico anterior/próximo |
| `[h` / `]h` | hunk anterior/próximo |
| `<Space>-` / `<Space>|` | split abaixo/direita |
| `Ctrl-h/j/k/l` | navegar entre painéis |
| `Ctrl-t` | terminal |
| `Ctrl-x` | fechar a aba/item ativo |
| `Esc` no terminal | entrar/sair da navegação Vi do terminal |
| `Ctrl-s` | sair do modo de inserção e salvar |
| `Alt-j/k` | mover linha/seleção |
| `Tab` no explorer | marcar o item e avançar para selecionar vários |
| `m` no explorer | mover os itens marcados para a pasta sob o cursor |
| `F5`, `F10`, `F11`, `F12` | continue, step over, into, out |

Use `zed: open keymap` para ver erros de ações e `dev: open key context view`
para diagnosticar conflitos dependentes de contexto.
