#!/usr/bin/env bash
# Build the SDK, pack it the way the release packs it for NuGet, install the
# .nupkg into this separate project, and run the integration tests against
# the live API.
#
# Required environment variables:
#   MAILCHIMP_MARKETING_INTEGRATION_TEST_TOKEN  API token for the test account
#   MAILCHIMP_MARKETING_INTEGRATION_TEST_EMAIL  An address on a real domain; tests add +tags to it
set -euo pipefail

here="$(cd "$(dirname "$0")" && pwd)"
root="$(dirname "$here")"
sdk="$root/src/Mailchimp.Marketing/Mailchimp.Marketing.csproj"

: "${MAILCHIMP_MARKETING_INTEGRATION_TEST_TOKEN:?MAILCHIMP_MARKETING_INTEGRATION_TEST_TOKEN must be set}"
: "${MAILCHIMP_MARKETING_INTEGRATION_TEST_EMAIL:?MAILCHIMP_MARKETING_INTEGRATION_TEST_EMAIL must be set}"

export DOTNET_NOLOGO=true

rm -rf "$here/packages" "$here/.nuget" "$here/bin" "$here/obj" "$here/TestResults"

# The same restore, build and pack steps as the publish job in ci.yml.
dotnet restore "$sdk"
dotnet build "$sdk" --no-restore -c Release
dotnet pack "$sdk" --no-build --no-restore -c Release -o "$here/packages"

version="$(dotnet msbuild "$sdk" -getProperty:Version)"
echo "Testing Mailchimp.Marketing $version"

cd "$here"
dotnet test -p:MailchimpMarketingVersion="$version" \
    --logger "console;verbosity=normal"
