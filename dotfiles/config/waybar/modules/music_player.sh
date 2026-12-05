#!/usr/bin/env bash
set -u
player=spotify
if ! playerctl -p "$player" status >/dev/null 2>&1; then player=ncspot; fi
case "${1:-grep}" in
 grep)
  status=$(playerctl -p "$player" status 2>/dev/null) || { printf '{"text":"","class":"stopped"}\n'; exit 0; }
  info=$(playerctl -p "$player" metadata --format '{{artist}} — {{title}}' 2>/dev/null) || info=''
  jq -cn --arg text "  $info" --arg status "${status,,}" '{text:$text,tooltip:$text,class:$status}'
  ;;
 pause) playerctl -p "$player" play-pause ;;
 previous) playerctl -p "$player" previous ;;
 next) playerctl -p "$player" next ;;
esac
