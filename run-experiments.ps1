
$ErrorActionPreference = "Stop"

# Experimental configuration
$work = 50000
$messageCount = 10
$warmupMessages = 2
$repetitions = 5
$clientId = 1

$pValues = @(0.25, 0.50, 0.75, 0.90)
$threadCounts = @(1, 2, 4, 8)

# Unique identifier for this complete experimental batch
$batchId = Get-Date -Format "yyyyMMdd-HHmmss-fff"

function Invoke-Experiment {
    param(
        [string]$Mode,
        [double]$P,
        [int]$Threads,
        [string]$RunId,
        [int]$Messages
    )

    $pText = $P.ToString(
        [System.Globalization.CultureInfo]::InvariantCulture
    )

    Write-Host ""
    Write-Host "--------------------------------------"
    Write-Host "Experiment: $RunId"
    Write-Host "Mode: $Mode | P: $pText | Threads: $Threads"
    Write-Host "Messages: $Messages"
    Write-Host "--------------------------------------"

    docker compose run --rm -T `
        -e "CLIENT_ID=$clientId" `
        -e "MESSAGE_COUNT=$Messages" `
        -e "WORK=$work" `
        -e "P=$pText" `
        -e "THREADS=$Threads" `
        -e "MODE=$Mode" `
        -e "RUN_ID=$RunId" `
        client1

    if ($LASTEXITCODE -ne 0) {
        throw "Experiment failed: $RunId"
    }
}

function Invoke-Configuration {
    param(
        [string]$Mode,
        [double]$P,
        [int]$Threads,
        [string]$RunPrefix
    )

    # Warm-up phase
    Write-Host ""
    Write-Host "WARM-UP PHASE"

    Invoke-Experiment `
        -Mode $Mode `
        -P $P `
        -Threads $Threads `
        -RunId "$RunPrefix-WARMUP" `
        -Messages $warmupMessages

    # Repeated measurement phase
    for ($rep = 1; $rep -le $repetitions; $rep++) {

        $runId = "$RunPrefix-R$rep"

        Write-Host ""
        Write-Host "REPETITION $rep OF $repetitions"

        Invoke-Experiment `
            -Mode $Mode `
            -P $P `
            -Threads $Threads `
            -RunId $runId `
            -Messages $messageCount
    }
}

Write-Host ""
Write-Host "======================================"
Write-Host "REPEATED CHAT BENCHMARK"
Write-Host "Batch ID: $batchId"
Write-Host "======================================"

# 1. Sequential baseline
$baselinePrefix = "Sequential-W${work}-$batchId"

Invoke-Configuration `
    -Mode "sequential" `
    -P 0.75 `
    -Threads 4 `
    -RunPrefix $baselinePrefix

# 2. Parallel configurations
foreach ($p in $pValues) {

    foreach ($threads in $threadCounts) {

        $pText = $p.ToString(
            [System.Globalization.CultureInfo]::InvariantCulture
        )

        $runPrefix = "Parallel-P${pText}-T${threads}-W${work}-$batchId"

        Invoke-Configuration `
            -Mode "parallel" `
            -P $p `
            -Threads $threads `
            -RunPrefix $runPrefix
    }
}

Write-Host ""
Write-Host "======================================"
Write-Host "ALL REPEATED EXPERIMENTS COMPLETED"
Write-Host "Batch ID: $batchId"
Write-Host "Measured configurations: 17"
Write-Host "Measured repetitions: 85"
Write-Host "Measured messages: 850"
Write-Host "Warm-up messages: 34"
Write-Host "Results saved in results/results.csv"
Write-Host "======================================"
