# PPC_Project_DiogoOliveira
# PPC Project – Diogo Oliveira

## 1. Project Overview

This project studies the effect of parallelizable workload and thread count on the processing time of a simplified chat-style backend.

The application consists of an ASP.NET Core server and C# console clients that communicate through HTTP. Each received message triggers a CPU-bound computation, which can be executed sequentially or in parallel.

The experiments evaluate different parallelizable-work fractions and maximum thread counts, comparing processing times against a sequential baseline.

## 2. Repository Structure

- `PPC_Project_DiogoOliveira.Server/` – ASP.NET Core backend.
- `PPC_Project_DiogoOliveira.Client/` – Console application used to send messages to the server.
- `PPC_Project_DiogoOliveira/` – Main project.
- `docker-compose.yml` – Docker Compose configuration for the server and three clients.
- `run-experiments.ps1` – PowerShell script that executes the complete benchmark.
- `analyze-results.ps1` – PowerShell script that validates and analyzes the experimental data.
- `results/` – Raw measurements and generated CSV summaries.
- `overleaf-sourcefiles/` – LaTeX source files, bibliography, figures and final report PDF.

## 3. Requirements

To build and run the application using Docker, you need:

- Windows with PowerShell.
- Docker Desktop installed and running.
- Docker Compose support (`docker compose`).

The supplied Dockerfiles are used to build the application containers.

## 4. Running the Application

Open PowerShell in the repository's root directory.

Build the Docker images and start the backend and three clients:

```powershell
docker compose up --build
```

The server is exposed on port `5000`.

The default configuration starts three clients. Each client sends two messages using the following parameters:

| Parameter | Value |
|---|---:|
| Work units | 50,000 |
| Parallelizable fraction (P) | 0.75 |
| Maximum threads | 4 |
| Execution mode | Parallel |
| Messages per client | 2 |

The server saves the processing results to:

```text
results/results.csv
```

The results directory is shared between the host machine and the server container through a Docker volume.

To stop the application, press `Ctrl+C`, then run:

```powershell
docker compose down
```

## 5. Running the Performance Experiments

The benchmark is automated using `run-experiments.ps1`.

First, build the server and client images:

```powershell
docker compose build server client1
```

Start the server in the background:

```powershell
docker compose up -d server
```

Then execute the experiment script:

```powershell
.\run-experiments.ps1
```

The script evaluates:

- Parallelizable-work fractions: `0.25`, `0.50`, `0.75` and `0.90`.
- Thread counts: `1`, `2`, `4` and `8`.
- One sequential baseline configuration.

Each configuration has two warm-up messages, followed by five repetitions of ten measured messages each.

The complete experiment therefore consists of 17 configurations, 85 measured repetitions, 850 measured messages and 34 warm-up messages.

A unique batch identifier is generated and displayed when the experiment starts.

The raw measurements are saved in:

```text
results/results.csv
```

## 6. Analyzing the Results

After the experiments have completed, run:

```powershell
.\analyze-results.ps1
```

The analysis script:

1. Selects the experimental batch specified by `$batchId` in the script.
2. Excludes warm-up measurements.
3. Checks the expected number of messages and consistency of checksums.
4. Calculates average processing times and standard deviations.
5. Calculates speedup and parallel efficiency relative to the sequential baseline.
6. Exports the aggregated results to CSV files.

The generated files are saved in the `results/` directory:

```text
results/run-averages-<batchId>.csv
results/summary-<batchId>.csv
```

**Important:** The current `analyze-results.ps1` uses the batch identifier `20261208-211257-481`, corresponding to the experimental results included in this repository. When analyzing a new experiment run, update the `$batchId` variable in that script to the new identifier printed by `run-experiments.ps1`.

## 7. Stopping the Backend

After completing the experiments and analysis, stop the Docker services:

```powershell
docker compose down
```

## 8. Experimental Data

The repository includes the experimental CSV data used in the report, including raw measurements, repetition averages and aggregated summaries.

The final report and its LaTeX source are available in the `overleaf-sourcefiles/` directory.
