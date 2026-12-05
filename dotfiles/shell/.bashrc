#
# ~/.bashrc
#

# If not running interactively, don't do anything
[[ $- == *i* ]] && source /usr/share/blesh/ble.sh --noattach

alias ls='ls --color=auto'
alias grep='grep --color=auto'
alias sleep='shutdown now'
alias lunar="~/GAMES/Lunar.AppImage"
alias netreload='nmcli networking off && nmcli networking on'
alias nvim="nvim"
alias nv="neovide --fork && exit"
alias react="pnpm create vite --template react-ts"
PS1='[\u@\h \W]\$ '
alias zed="zeditor . && exit"

# eza
alias l='eza -l --icons'
alias ll='eza -la --icons'
alias lt='eza -l --icons --tree'
alias la='eza -la --icons'
alias cl='cl() { builtin cd "$@" && eza -la --icons; }; cl'

# zoxide
eval "$(zoxide init bash)"

# pnpm
export PNPM_HOME="/home/sukespinho/.local/share/pnpm"
case ":$PATH:" in
":$PNPM_HOME:"*) ;;
*) export PATH="$PNPM_HOME:$PATH" ;;
esac
# pnpm end
export PATH="/home/sukespinho/.config/herd-lite/bin:$PATH"
export PHP_INI_SCAN_DIR="/home/sukespinho/.config/herd-lite/bin:$PHP_INI_SCAN_DIR"
export PATH="$PATH:$HOME/.dotnet/tools"

# yazi
function y() {
  local tmp="$(mktemp -t "yazi-cwd.XXXXXX")" cwd
  command yazi "$@" --cwd-file="$tmp"
  IFS= read -r -d '' cwd <"$tmp"
  [ "$cwd" != "$PWD" ] && [ -d "$cwd" ] && builtin cd -- "$cwd"
  rm -f -- "$tmp"
}

# Created by `pipx` on 2026-04-02 00:32:11
export PATH="$PATH:/home/sukespinho/.local/bin"
[[ ${BLE_VERSION-} ]] && ble-attach

export PATH=$PATH:/home/sukespinho/.spicetify

# Added by LM Studio CLI (lms)
export PATH="$PATH:/home/sukespinho/.lmstudio/bin"
# End of LM Studio CLI section
export BUN_INSTALL="$HOME/.bun"
export PATH="$BUN_INSTALL/bin:$PATH"
export PATH="$HOME/go/bin:$PATH"
export PNPM_HOME="$HOME/.local/share/pnpm"
export PATH="$PNPM_HOME:$PATH"
export PNPM_HOME="$HOME/.local/share/pnpm"
export PATH="$PNPM_HOME/bin:$PATH"
eval "$(~/.local/bin/mise activate bash)"
eval "$(mise activate bash)"


# Load Angular CLI autocompletion.
source <(ng completion script)
export VCPKG_ROOT="$HOME/.local/share/vcpkg"
