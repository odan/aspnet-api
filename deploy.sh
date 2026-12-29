#!/usr/bin/env bash
set -euo pipefail

if [[ $# -ne 1 || ! "$1" =~ ^[a-zA-Z0-9.-]+$ ]]; then
    echo "Usage: sudo ./deploy.sh PUBLIC_HOSTNAME" >&2
    exit 2
fi

archive="$(dirname -- "$0")/demo-linux-x64.zip"
hostname=$1
live=/opt/demo-api
service=demo-api.service

# Allow one deployment at a time.
exec 9>/run/lock/demo-api-deploy.lock
flock -n 9 || { echo "Another deployment is running." >&2; exit 1; }
[[ -d "$live" && ! -L "$live" ]] || { echo "Expected an installed directory at $live." >&2; exit 1; }

release=$(mktemp -d /opt/demo-api-release.XXXXXXXX)
next=$release/new
previous=$release/previous

echo "Archive: $archive"
echo "Hostname: $hostname"
echo "Live directory: $live"
echo "Service: $service"
echo "Temporary directory: $release"
echo "Next release: $next"
echo "Previous release: $previous"

if ! read -r -p "Extract the archive and deploy? [y/N] " answer || [[ ! "$answer" =~ ^([Yy]|[Yy][Ee][Ss])$ ]]; then
    rmdir -- "$release"
    echo "Deployment canceled."
    exit 1
fi

# Extraction verifies ZIP checksums before the service is stopped.
unzip -q "$archive" -d "$next"

systemctl stop "$service"
mv -T "$live" "$previous"
mv -T "$next" "$live"
systemctl start "$service"

curl --disable --silent --show-error --fail --noproxy '*' --retry 20 --retry-connrefused \
    --retry-delay 1 --retry-max-time 45 --max-time 5 --resolve "$hostname:443:127.0.0.1" \
    "https://$hostname/" --output /dev/null
echo "Deployment verified. Previous release: $previous"
