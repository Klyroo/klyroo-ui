#!/usr/bin/env bash
# Starts the two MAUI samples on a Mac, on each page, in light and dark, and takes a picture of each: a way to see the controls on iOS and Mac Catalyst
# without owning a Mac (Actions, "MAUI on Apple", Run workflow). Fails when a sample stops, logs an unhandled exception or does not draw
# its page; how the page looks is for a person to judge.
#   build/run-apple-samples.sh ios|maccatalyst <output folder>
set -euo pipefail

platform=${1:?ios or maccatalyst}
mkdir -p "${2:?the folder of the pictures}"
out=$(cd "$2" && pwd)
root=$(cd "$(dirname "$0")/.." && pwd)
cd "$root/samples"
case $platform in
  ios) rid=iossimulator-arm64 ;;
  maccatalyst) rid=maccatalyst-arm64 ;;
  *) echo "Unknown platform: $platform" >&2; exit 2 ;;
esac
failed=0

build() { # project folder, which holds a solution of the same name
  dotnet build "$1/$(basename "$1").csproj" -f "net11.0-$platform" -c Release "-p:RuntimeIdentifier=$rid" --nologo
  app=$(ls -d "$1/bin/Release/net11.0-$platform/$rid/"*.app | head -n 1)
}

if [ "$platform" = ios ]; then
  # A usual iPhone (not a Pro, a foldable or an iPad) of the newest iOS installed.
  device=$(xcrun simctl list devices available -j | python3 -c '
import json, re, sys
phones = [([int(n) for n in runtime.split(".iOS-")[1].split("-")], d["name"], d["udid"])
          for runtime, devices in json.load(sys.stdin)["devices"].items() if ".iOS-" in runtime
          for d in devices if re.fullmatch(r"iPhone \d+", d["name"])]
version, name, udid = max(phones)
print(udid)
print(name, "iOS", ".".join(map(str, version)), file=sys.stderr)')
  xcrun simctl boot "$device"
  xcrun simctl bootstatus "$device" -b
else
  # The number of the largest window of a process: screencapture then takes that window alone.
  tools=$(mktemp -d)
  trap 'rm -rf "$tools"' EXIT
  cat > "$tools/window.swift" <<'SWIFT'
import CoreGraphics
let pid = Int(CommandLine.arguments[1])!
let windows = CGWindowListCopyWindowInfo([.optionOnScreenOnly, .excludeDesktopElements], kCGNullWindowID) as! [[String: Any]]
func area(_ w: [String: Any]) -> Double { let b = w["kCGWindowBounds"] as! [String: Double]; return b["Width"]! * b["Height"]! }
if let w = windows.filter({ $0["kCGWindowOwnerPID"] as? Int == pid }).max(by: { area($0) < area($1) }) { print(w["kCGWindowNumber"]!) }
SWIFT
  swiftc -o "$tools/window" "$tools/window.swift"
fi

shot() { # application id, picture name, page, screen, theme
  local log="$out/$2.log" pid ok=1 window tries=0
  if [ "$platform" = ios ]; then
    SIMCTL_CHILD_KLYROO_SAMPLE_PAGE=$3 SIMCTL_CHILD_KLYROO_SAMPLE_SCREEN=$4 SIMCTL_CHILD_KLYROO_SAMPLE_THEME=$5 \
      xcrun simctl launch --console --terminate-running-process "$device" "$1" > "$log" 2>&1 &
  else
    KLYROO_SAMPLE_PAGE=$3 KLYROO_SAMPLE_SCREEN=$4 KLYROO_SAMPLE_THEME=$5 \
      "$app/Contents/MacOS/$(defaults read "$PWD/$app/Contents/Info" CFBundleExecutable)" > "$log" 2>&1 &
  fi
  pid=$!
  # The app writes this line once its page is there. The two seconds after it are for what moves: the opening of the modal, the keyboard.
  until grep -q 'KLYROO_SAMPLE drawn' "$log"; do
    tries=$((tries + 1))
    if [ $tries -gt 80 ] || ! kill -0 "$pid" 2>/dev/null; then echo "The page was not drawn" >> "$log"; ok=0; break; fi
    sleep 0.5
  done
  sleep 2
  # The command ends with the app: it is still there when the app is.
  kill -0 "$pid" 2>/dev/null || ok=0
  if [ "$platform" = ios ]; then
    xcrun simctl io "$device" screenshot "$out/$2.png" > /dev/null 2>&1 || ok=0
    xcrun simctl terminate "$device" "$1" > /dev/null 2>&1 || true
  else
    window=$("$tools/window" "$pid" || true)
    if [ -n "$window" ]; then
      screencapture -x -o -l "$window" "$out/$2.png" || ok=0
    else
      echo "No window" >> "$log"
      screencapture -x "$out/$2.png" || true
      ok=0
    fi
    kill "$pid" 2>/dev/null || true
  fi
  wait "$pid" 2>/dev/null || true
  if grep -qiE 'unhandled exception|terminating app due to' "$log"; then ok=0; fi
  if [ $ok = 1 ]; then echo "ok      $2"; else echo "FAILED  $2"; tail -n 40 "$log"; failed=1; fi
}

native=Klyroo.Maui.Native
build $native
if [ "$platform" = ios ]; then xcrun simctl install "$device" "$app"; fi
# When the first page does not come, the others would not either.
shot dev.klyroo.maui.controls native-first-start controls 0 light
if [ $failed = 0 ]; then
  for theme in light dark; do
    for screen in 0 1 2 3; do shot dev.klyroo.maui.controls "native-controls-$screen-$theme" controls $screen $theme; done
    shot dev.klyroo.maui.controls "native-field-$theme" field 0 $theme
    for screen in 0 1 2; do shot dev.klyroo.maui.controls "native-more-$screen-$theme" more $screen $theme; done
    shot dev.klyroo.maui.controls "native-modal-$theme" modal 0 $theme
  done
fi

build Klyroo.Maui/Klyroo.Maui
if [ "$platform" = ios ]; then xcrun simctl install "$device" "$app"; fi
native_failed=$failed
failed=0
shot dev.klyroo.maui hybrid-first-start / 0 light
if [ $failed = 0 ]; then
  for theme in light dark; do
    for page in / /forms /overlays /dashboard; do
      name=${page#/}
      shot dev.klyroo.maui "hybrid-${name:-home}-$theme" $page 0 $theme
    done
  done
fi
exit $((failed || native_failed))
