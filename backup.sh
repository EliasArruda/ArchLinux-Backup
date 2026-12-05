#!/usr/bin/env bash
set -Eeuo pipefail

ROOT="$(cd "$(dirname "$0")" && pwd)"
mkdir -p "$ROOT"/{dotfiles/config,dotfiles/shell,dotfiles/local-bin,packages,system}

echo "==> Backup de configuracoes..."

rsync -a --delete --delete-excluded \
  --exclude='**/Cache/' \
  --exclude='**/cache/' \
  --exclude='**/.cache/' \
  --exclude='**/CachedExtensionVSIXs/' \
  --exclude='**/artifact-sessions/' \
  --exclude='discord/' \
  --exclude='**/Code/CachedData/' \
  "$HOME/.config/" "$ROOT/dotfiles/config/"

for f in .bashrc .bash_profile .zshrc .zprofile .profile .gitconfig; do
  [[ -f "$HOME/$f" ]] && cp "$HOME/$f" "$ROOT/dotfiles/shell/"
done

if [[ -d "$HOME/.local/bin" ]]; then
  rsync -a --delete --delete-excluded --exclude='mise' "$HOME/.local/bin/" "$ROOT/dotfiles/local-bin/"
fi

echo "==> Exportando pacotes..."
pacman -Qqe > "$ROOT/packages/pacman.txt"
pacman -Qqm > "$ROOT/packages/aur.txt"

if command -v flatpak >/dev/null 2>&1; then
  flatpak list --app --columns=application > "$ROOT/packages/flatpak.txt"
fi

echo "==> Exportando sistema..."
systemctl list-unit-files --state=enabled > "$ROOT/system/services.txt"
systemctl --user list-unit-files --state=enabled > "$ROOT/system/user-services.txt" 2>&1 || true
uname -a > "$ROOT/system/system-info.txt"
lsblk -f > "$ROOT/system/disks.txt"
lspci -nnk > "$ROOT/system/hardware.txt"

echo "==> Backup concluido!"
