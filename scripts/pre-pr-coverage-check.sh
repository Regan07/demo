#!/bin/bash

echo "🔍 Running pre-PR code coverage check..."

set -e  # Exit immediately on error

# Build and test
dotnet restore
dotnet build
dotnet test --collect:"XPlat Code Coverage" --settings coverlet.runsettings

# Find the Cobertura report
report_path=$(find . -type f -name 'coverage.cobertura.xml' | head -n 1)
if [ ! -f "$report_path" ]; then
  echo "❌ Coverage report not found. Did the tests run correctly?"
  exit 1
fi

# Generate Cobertura summary
reportgenerator -reports:"$report_path" -targetdir:"coveragereport" -reporttypes:"Cobertura"

# Fetch main branch for diff
git fetch origin digitool_live

# Run diff-cover
diff-cover coveragereport/Cobertura.xml \
  --compare-branch=origin/digitool_live \
  --fail-under=80

echo "✅ Code coverage on changed lines meets threshold."
