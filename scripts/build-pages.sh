#!/usr/bin/env bash
set -euo pipefail

if [[ $# -ne 1 || -z $1 ]]; then
    printf 'Usage: bash scripts/build-pages.sh <new-output-directory>\n' >&2
    exit 2
fi

repository_root=$(cd -- "$(dirname -- "${BASH_SOURCE[0]}")/.." && pwd)
destination=$1

site_files=(
    index.html
    zh-TW/index.html
    assets/css/site.css
    assets/js/presentation-preview.js
    assets/img/og-cover.png
)
presentations=(
    ai-driven-sdlc-architecture.pdf
    ai-driven-sdlc-architecture.pptx
    ai-driven-sdlc-architecture.zh-TW.pdf
    ai-driven-sdlc-architecture.zh-TW.pptx
)

# The presentation cards identify the approved f060b59 files.
(
    cd -- "$repository_root/docs/architecture"
    sha256sum --check --strict <<'CHECKSUMS'
97daa60415e987279f665aaed0e32ea0cccc31d2578dab55c957cbc50d2d14bd  ai-driven-sdlc-architecture.pdf
4e93fef273e084440c6b89299f020e85c7553f50cfb1d166f1330f0b96c11692  ai-driven-sdlc-architecture.pptx
912c746ad4978b4107a7640bb9bb42ad262db600bc677e992a609f636ff81c60  ai-driven-sdlc-architecture.zh-TW.pdf
a982d5dd4c61fd73f662b7a8d65c87dfd9d0458d6284e3ffa94596be3344d489  ai-driven-sdlc-architecture.zh-TW.pptx
CHECKSUMS
)

for path in "${site_files[@]}"; do
    if [[ ! -s $repository_root/site/$path ]]; then
        printf 'Missing or empty site file: %s\n' "$path" >&2
        exit 1
    fi
done

# Require a new directory so a previous assembly cannot leak into the artifact.
mkdir -- "$destination"
mkdir -p -- "$destination/zh-TW" "$destination/assets/css" "$destination/assets/js" "$destination/assets/img" "$destination/presentations"

for path in "${site_files[@]}"; do
    install -m 0644 -- "$repository_root/site/$path" "$destination/$path"
done

for filename in "${presentations[@]}"; do
    source_file="$repository_root/docs/architecture/$filename"
    published_file="$destination/presentations/$filename"
    install -m 0644 -- "$source_file" "$published_file"
    cmp -- "$source_file" "$published_file"
done

printf 'Assembled Pages site at %s\n' "$destination"
