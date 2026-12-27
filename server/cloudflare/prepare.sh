#!/usr/bin/env bash
# Makes a published site fit Cloudflare Pages, in place:
#
#   dotnet publish src/Fundament.App -o artifacts/site
#   bash server/cloudflare/prepare.sh artifacts/site/wwwroot
#
# The free plan takes at most 20,000 files of at most 25 MiB each. Cloudflare compresses by itself, and the recordings
# are put together in packs. A device then waits with the sound until an adult chooses it. The home server does not need this.
set -euo pipefail

site=${1:?"Which folder has the site?"}
here=$(cd "$(dirname "$0")" && pwd)
[ -s "$site/content/manifest.json" ] || { echo "$site is not a published site." >&2; exit 1; }

find "$site" -type f \( -name '*.br' -o -name '*.gz' \) -delete
dotnet run --project "$here/../../src/Fundament.Publishing" -- pack "$site/content"
cp "$here/_headers" "$site/_headers"

files=$(find "$site" -type f | wc -l)
large=$(find "$site" -type f -size +25M)
echo "$files files"
[ "$files" -le 20000 ] || { echo "Cloudflare Pages takes at most 20,000 files on the free plan." >&2; exit 1; }
[ -z "$large" ] || { echo "Too large for Cloudflare Pages: $large" >&2; exit 1; }
