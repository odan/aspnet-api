#!/usr/bin/env bash
set -euo pipefail

dotnet msbuild "Demo/Demo.csproj" -t:PublishLinux
