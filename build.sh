#!/usr/bin/env bash
# Package and (optionally) install The Cycle of Divinity.
#
#   ./build.sh                  test, package and verify (dist/)
#   ./build.sh --install        ...then copy the mod into "$VPET_GAME_DIR/mod"
#   ./build.sh --uninstall      remove the installed mod folder and exit
#   ./build.sh --skip-tests     skip the unit tests
#
# VPET_GAME_DIR defaults to the first VPet install found in the usual Steam library paths.
set -euo pipefail

ROOT="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
TESTS="$ROOT/tests/VPet.Plugin.GoldenBoost.Tests/VPet.Plugin.GoldenBoost.Tests.csproj"
VERIFIER="$ROOT/tools/PackageVerifier/PackageVerifier.csproj"
MOD_FOLDER="The Cycle of Divinity"
LEGACY_MOD_FOLDER="1200_GoldenBoost"
DIST="$ROOT/dist"
CONFIG=Release
VERSION="$(sed -n 's/.*ver#\([0-9]*\).*/\1/p' "$ROOT/mod/info.lps" | head -1)"

INSTALL=0 UNINSTALL=0 SKIP_TESTS=0
for arg in "$@"; do
  case "$arg" in
    --install) INSTALL=1 ;;
    --uninstall) UNINSTALL=1 ;;
    --skip-tests) SKIP_TESTS=1 ;;
    -h|--help) sed -n '2,9p' "$0"; exit 0 ;;
    *) echo "unknown option: $arg" >&2; exit 2 ;;
  esac
done

find_game_dir() {
  local candidates=(
    "${VPET_GAME_DIR:-}"
    "/mnt/Game/SteamLibrary/steamapps/common/VPet"
    "$HOME/.local/share/Steam/steamapps/common/VPet"
    "$HOME/.steam/steam/steamapps/common/VPet"
  )
  for dir in "${candidates[@]}"; do
    if [[ -n "$dir" && -f "$dir/VPet-Simulator.Unified.dll" ]]; then
      echo "$dir"
      return 0
    fi
  done
  return 1
}

game_running() { pgrep -f 'VPet-Simulator\.(MutiPlatform|Windows)' >/dev/null 2>&1; }

GAME_DIR="$(find_game_dir || true)"

if (( UNINSTALL )); then
  [[ -n "$GAME_DIR" ]] || { echo "VPet install not found; set VPET_GAME_DIR." >&2; exit 1; }
  game_running && { echo "Close VPet before uninstalling." >&2; exit 1; }
  rm -rf -- "$GAME_DIR/mod/$MOD_FOLDER" "$GAME_DIR/mod/$LEGACY_MOD_FOLDER"
  echo "Removed $GAME_DIR/mod/$MOD_FOLDER"
  exit 0
fi

command -v dotnet >/dev/null || { echo "dotnet SDK 8.0 or newer is required." >&2; exit 1; }
export DOTNET_CLI_TELEMETRY_OPTOUT=1 DOTNET_NOLOGO=1

echo "==> The Cycle of Divinity (ver $VERSION)"

if (( ! SKIP_TESTS )); then
  echo "==> Running unit tests"
  dotnet test "$TESTS" -c "$CONFIG" --nologo -v quiet
fi

PLUGIN="$ROOT/src/VPet.Plugin.GoldenBoost/VPet.Plugin.GoldenBoost.csproj"
echo "==> Building code plugin"
dotnet build "$PLUGIN" -c "$CONFIG" --nologo -v quiet

echo "==> Assembling $DIST/$MOD_FOLDER"
STAGE="$DIST/$MOD_FOLDER"
rm -rf "$DIST"
mkdir -p "$STAGE/lang" "$STAGE/pet" "$STAGE/food" "$STAGE/image/food" "$STAGE/plugin" "$STAGE/text"
cp "$ROOT/mod/info.lps" "$ROOT/mod/icon.png" "$STAGE/"
cp "$ROOT/mod/lang/"*.lps "$STAGE/lang/"
cp "$ROOT/mod/pet/"*.lps "$STAGE/pet/"
cp "$ROOT/mod/food/"*.lps "$STAGE/food/"
cp "$ROOT/mod/text/"*.lps "$STAGE/text/"
cp "$ROOT/mod/image/food/"*.png "$STAGE/image/food/"
cp "$ROOT/src/VPet.Plugin.GoldenBoost/bin/$CONFIG/VPet.Plugin.GoldenBoost.dll" "$STAGE/plugin/"

ZIP="$DIST/VPet-Golden-Boost.zip"
(cd "$DIST" && zip -qrX "$ZIP" "$MOD_FOLDER")
(cd "$DIST" && sha256sum "$(basename "$ZIP")" > "$(basename "$ZIP").sha256")

echo "==> Verifying package"
VERIFY_ARGS=("$STAGE")
if [[ -n "$GAME_DIR" ]]; then
  LOG_VERSION="$(grep -ao '版本=[0-9]*\.[0-9]*\.[0-9]*' "$GAME_DIR/vpet.log" 2>/dev/null | tail -1 | cut -d= -f2 || true)"
  if [[ -n "$LOG_VERSION" ]]; then
    IFS=. read -r MAJOR MINOR PATCH <<<"$LOG_VERSION"
    VERIFY_ARGS+=(--game-version "$((10#$MAJOR * 10000 + 10#$MINOR * 100 + 10#$PATCH))")
  fi
fi
dotnet run --project "$VERIFIER" -c "$CONFIG" -v quiet -- "${VERIFY_ARGS[@]}"

migrate_mod_settings() {
  local setting="$1"
  [[ -f "$setting" ]] || return 0
  python3 - "$setting" <<'PY'
from pathlib import Path
import sys

path = Path(sys.argv[1])
text = path.read_text(encoding="utf-8")
replacements = (
    ("goldenboost", "the cycle of divinity"),
    ("GoldenBoost", "The Cycle of Divinity"),
)
for old, new in replacements:
    text = text.replace(old, new)
path.write_text(text, encoding="utf-8")
PY
}

if (( INSTALL )); then
  [[ -n "$GAME_DIR" ]] || { echo "VPet install not found; set VPET_GAME_DIR." >&2; exit 1; }
  game_running && { echo "Close VPet before installing." >&2; exit 1; }
  TARGET="$GAME_DIR/mod/$MOD_FOLDER"
  rm -rf -- "$TARGET" "$GAME_DIR/mod/$LEGACY_MOD_FOLDER"
  cp -r "$STAGE" "$TARGET"
  migrate_mod_settings "$GAME_DIR/Setting.lps"
  echo "==> Installed to $TARGET"
fi

echo "==> Done"
echo "    Mod folder: $STAGE"
echo "    Archive:    $ZIP"
