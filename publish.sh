#!/usr/bin/env bash
set -euo pipefail

dotnet msbuild "src/Demo.csproj" -t:PublishLinux
