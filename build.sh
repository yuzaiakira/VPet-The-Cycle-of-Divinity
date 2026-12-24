#!/usr/bin/env bash
# Build, test, package and (optionally) install VPet Golden Boost.
#
#   ./build.sh                  test, build, package and verify (dist/)
#   ./build.sh --install        ...then copy the mod into "$VPET_GAME_DIR/mod"
#   ./build.sh --uninstall      remove the installed mod folder and exit
#   ./build.sh --skip-tests     skip the unit tests
#   ./build.sh --against-game   compile against the installed game's DLLs instead of NuGet
#
# VPET_GAME_DIR defaults to the first VPet install found in the usual Steam library paths.
set -euo pipefail

ROOT="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
PROJECT="$ROOT/src/VPet.Plugin.GoldenBoost/VPet.Plugin.GoldenBoost.csproj"
TESTS="$ROOT/tests/VPet.Plugin.GoldenBoost.Tests/VPet.Plugin.GoldenBoost.Tests.csproj"
VERIFIER="$ROOT/tools/PackageVerifier/PackageVerifier.csproj"
MOD_FOLDER="1200_GoldenBoost"
DIST="$ROOT/dist"
CONFIG=Release

INSTALL=0 UNINSTALL=0 SKIP_TESTS=0 AGAINST_GAME=0
for arg in "$@"; do
  case "$arg" in
    --install) INSTALL=1 ;;
    --uninstall) UNINSTALL=1 ;;
    --skip-tests) SKIP_TESTS=1 ;;
    --against-game) AGAINST_GAME=1 ;;
    -h|--help) sed -n '2,11p' "$0"; exit 0 ;;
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
  rm -rf -- "$GAME_DIR/mod/$MOD_FOLDER"
  echo "Removed $GAME_DIR/mod/$MOD_FOLDER"
  exit 0
fi

command -v dotnet >/dev/null || { echo "dotnet SDK 8.0 or newer is required." >&2; exit 1; }
export DOTNET_CLI_TELEMETRY_OPTOUT=1 DOTNET_NOLOGO=1

VERSION="$(sed -n 's:.*<Version>\(.*\)</Version>.*:\1:p' "$PROJECT")"
echo "==> VPet Golden Boost $VERSION"

BUILD_PROPS=()
if (( AGAINST_GAME )); then
  [[ -n "$GAME_DIR" ]] || { echo "--against-game needs a VPet install; set VPET_GAME_DIR." >&2; exit 1; }
  BUILD_PROPS+=("-p:VPetGameDir=$GAME_DIR")
  echo "==> Compiling against $GAME_DIR"
fi

if (( ! SKIP_TESTS )); then
  echo "==> Running unit tests"
  dotnet test "$TESTS" -c "$CONFIG" --nologo -v quiet
fi

echo "==> Building plugin"
OUT="$ROOT/build/plugin"
rm -rf "$OUT"
dotnet build "$PROJECT" -c "$CONFIG" --nologo -v quiet -o "$OUT" "${BUILD_PROPS[@]}"

echo "==> Assembling $DIST/$MOD_FOLDER"
STAGE="$DIST/$MOD_FOLDER"
rm -rf "$DIST"
mkdir -p "$STAGE/plugin" "$STAGE/lang"
cp "$ROOT/mod/info.lps" "$ROOT/mod/icon.png" "$STAGE/"
cp "$ROOT/mod/lang/"*.lps "$STAGE/lang/"
cp "$OUT/VPet.Plugin.GoldenBoost.dll" "$STAGE/plugin/"

ZIP="$DIST/VPet-Golden-Boost-$VERSION.zip"
(cd "$DIST" && zip -qrX "$ZIP" "$MOD_FOLDER")
(cd "$DIST" && sha256sum "$(basename "$ZIP")" > "$(basename "$ZIP").sha256")

echo "==> Verifying package"
VERIFY_ARGS=("$STAGE")
if [[ -n "$GAME_DIR" ]]; then
  VERIFY_ARGS+=(--game-dir "$GAME_DIR")
  LOG_VERSION="$(grep -ao '版本=[0-9]*\.[0-9]*\.[0-9]*' "$GAME_DIR/vpet.log" 2>/dev/null | tail -1 | cut -d= -f2 || true)"
  if [[ -n "$LOG_VERSION" ]]; then
    IFS=. read -r MAJOR MINOR PATCH <<<"$LOG_VERSION"
    VERIFY_ARGS+=(--game-version "$((10#$MAJOR * 10000 + 10#$MINOR * 100 + 10#$PATCH))")
  fi
fi
dotnet run --project "$VERIFIER" -c "$CONFIG" -v quiet -- "${VERIFY_ARGS[@]}"

if (( INSTALL )); then
  [[ -n "$GAME_DIR" ]] || { echo "VPet install not found; set VPET_GAME_DIR." >&2; exit 1; }
  game_running && { echo "Close VPet before installing." >&2; exit 1; }
  TARGET="$GAME_DIR/mod/$MOD_FOLDER"
  rm -rf -- "$TARGET"
  cp -r "$STAGE" "$TARGET"
  echo "==> Installed to $TARGET"
fi

echo "==> Done"
echo "    Mod folder: $STAGE"
echo "    Archive:    $ZIP"
