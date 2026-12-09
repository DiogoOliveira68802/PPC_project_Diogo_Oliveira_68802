
$ErrorActionPreference = "Stop"

# Experimental batch to analyse
$batchId = "20261208-211257-481"

# Load the CSV data
$rows = Import-Csv .\results\results.csv

$batchRows = @($rows | Where-Object {
    $_.RunId -like "*$batchId*"
})

# Exclude warm-up records
$measured = @($batchRows | Where-Object {
    $_.RunId -notmatch "-WARMUP$"
})

# Check expected number of messages
if ($measured.Count -ne 850) {
    throw "Expected 850 measured messages, found $($measured.Count)."
}

# Calculate the average time for each repetition
$runSummaries = @(
    $measured | Group-Object RunId | ForEach-Object {

        $runRows = $_.Group
        $first = $runRows[0]

        $times = @(
            $runRows | ForEach-Object {
                [double]::Parse(
                    $_.ProcessingTimeMs,
                    [System.Globalization.CultureInfo]::InvariantCulture
                )
            }
        )

        $average = ($times | Measure-Object -Average).Average

        [PSCustomObject]@{
            RunId = $_.Name
            Mode = $first.Mode
            P = [double]::Parse(
                $first.P,
                [System.Globalization.CultureInfo]::InvariantCulture
            )
            Threads = [int]$first.Threads
            Work = [int]$first.Work
            Messages = $times.Count
            RunAverageMs = $average
            ChecksumConsistent = (
                @($runRows.Checksum | Select-Object -Unique).Count -eq 1
            )
        }
    }
)

if ($runSummaries.Count -ne 85) {
    throw "Expected 85 repetitions, found $($runSummaries.Count)."
}

if (@($runSummaries | Where-Object {
    $_.Messages -ne 10 -or -not $_.ChecksumConsistent
}).Count -gt 0) {
    throw "Some repetitions have incorrect message counts or checksums."
}

# Calculate the sequential baseline
$baseline = (
    $runSummaries |
    Where-Object { $_.Mode -eq "Sequential" } |
    Measure-Object -Property RunAverageMs -Average
).Average

# Group repetitions by experimental configuration
$summary = @(
    $runSummaries |
    Group-Object Mode, P, Threads, Work |
    ForEach-Object {

        $runs = @($_.Group)
        $values = @($runs | ForEach-Object {
            $_.RunAverageMs
        })

        $mean = ($values | Measure-Object -Average).Average

        # Sample standard deviation across repetitions
        $sumSquares = 0.0

        foreach ($value in $values) {
            $sumSquares += [math]::Pow(($value - $mean), 2)
        }

        $stdDev = [math]::Sqrt(
            $sumSquares / ($values.Count - 1)
        )

        $first = $runs[0]

        $speedup = $null
        $efficiency = $null

        if ($first.Mode -eq "Parallel") {
            $speedup = $baseline / $mean
            $efficiency = ($speedup / $first.Threads) * 100
        }

        [PSCustomObject]@{
            Mode = $first.Mode
            P = $first.P
            Threads = $first.Threads
            Work = $first.Work
            RunCount = $values.Count
            MessagesPerRun = 10
            MeanMs = [math]::Round($mean, 3)
            StdDevMs = [math]::Round($stdDev, 3)
            Speedup = if ($null -ne $speedup) {
                [math]::Round($speedup, 3)
            } else { "" }
            EfficiencyPercent = if ($null -ne $efficiency) {
                [math]::Round($efficiency, 2)
            } else { "" }
        }
    }
)

if (@($summary | Where-Object {
    $_.RunCount -ne 5
}).Count -gt 0) {
    throw "At least one configuration does not have five repetitions."
}

# Export detailed and aggregated results
$runSummaries |
    Export-Csv ".\results\run-averages-$batchId.csv" `
    -NoTypeInformation -Encoding UTF8

$summary |
    Export-Csv ".\results\summary-$batchId.csv" `
    -NoTypeInformation -Encoding UTF8

# Display results
Write-Host ""
Write-Host "SEQUENTIAL BASELINE: $([math]::Round($baseline, 3)) ms"
Write-Host ""
Write-Host "EXPERIMENTAL SUMMARY"

$summary |
    Sort-Object P, Threads, Mode |
    Format-Table Mode, P, Threads, RunCount, MeanMs,
        StdDevMs, Speedup, EfficiencyPercent -AutoSize

Write-Host ""
Write-Host "Analysis completed successfully."
Write-Host "Summary saved in results/summary-$batchId.csv"
