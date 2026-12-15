# NVT-01 performance verification

[CIHD-37](https://kadiraltintas.atlassian.net/browse/CIHD-37) · QT-01 · NFR-01 · AC-NFR-01-01 through -06 · BR-12 and BR-21

[DOC-006 §§4 and 5.1](../../docs/non-functional-requirements.md#51-nfr-01--performance-efficiency) defines the workload and limits. The [approved baseline](../../docs/requirements-validation-and-baseline.md) and the [controlled changes](../../docs/requirements-change-log.md) remain unchanged.

## Result

**PASS in the measured Windows configuration.** All three independent runs met the thresholds. Across 13,520 measured operations and 18,928 requests, there were no unexpected failures. The highest group p95 was 507.80 ms against the 2,000 ms ceiling. Each group had at least 448 samples per run (minimum 100). All 20 sessions participated in every round.

### Latency and workload

Cells show the sample count and p95 in milliseconds. The achieved share matched the target in every run.

| Operation | Share | Run 1 · n / ms | Run 2 · n / ms | Run 3 · n / ms |
| --- | --- | --- | --- | --- |
| List | 30% | 1344 / 43.97 | 1368 / 45.78 | 1344 / 41.68 |
| Detail | 30% | 1344 / 34.52 | 1368 / 35.12 | 1344 / 33.43 |
| Dashboard | 20% | 896 / 56.12 | 912 / 57.61 | 896 / 52.98 |
| Create | 10% | 448 / 504.09 | 456 / 354.39 | 448 / 501.66 |
| Workflow | 10% | 448 / 506.62 | 456 / 507.29 | 448 / 507.80 |

### Individual results

| Run | Warm-up (s) | Measured (s) | Operations | HTTP requests | Unexpected failures (<1%) | Available | Outcome |
| --- | --- | --- | --- | --- | --- | --- | --- |
| 1 | 60.038 | 300.765 | 4480 | 6272 | 0 (0.00%) | Yes | PASS |
| 2 | 61.088 | 300.908 | 4560 | 6384 | 0 (0.00%) | Yes | PASS |
| 3 | 60.013 | 300.334 | 4480 | 6272 | 0 (0.00%) | Yes | PASS |

| Run | Warm-up operations | Tickets after warm-up | Tickets at end | Measured growth | Starts / resolutions | History at end |
| --- | --- | --- | --- | --- | --- | --- |
| 1 | 880 | 1088 | 1536 | +448 | 224 / 224 | 6415 |
| 2 | 940 | 1094 | 1550 | +456 | 228 / 228 | 6449 |
| 3 | 920 | 1092 | 1540 | +448 | 224 / 224 | 6424 |

Every run began with 1,000 tickets. Warm-up writes persisted into measurement. No warm-up errors were observed. The largest individual latency was 550.50 ms. These results require no latency correction for the measured environment.

## Test conditions

- Application [540e75a](https://github.com/kdraltntas/Campus-IT-HelpDesk/commit/540e75af750fb47cc0cbc94959adbe385ed3101b), published in Release with SDK 10.0.405. Production Kestrel, ASP.NET Core and .NET 10.0.16, EF Core SQLite 10.0.15, SQLite 3.53.3, default application logging, persistent local SQLite files. No product changes.
- Windows 11 build 26300, Intel Core i7-13650HX, 20 host logical CPUs, 63.69 GiB available to .NET as reported by the host GC. The server used logical CPUs 0 and 1 with a 4 GiB managed heap ceiling. The separate .NET 10 HTTP client ran on the same host over HTTPS loopback.
- **Environment exception under §4.2.** The Docker engine was inaccessible in this session. Affinity limits processor placement and the GC limit covers managed heap memory only. Native Windows file I/O, shared host resources and memory accounting differ from Docker Desktop/WSL 2 with a 2-CPU quota and 4 GiB total memory cap. These results apply to this configuration. Repeat on the reference container before making container performance claims.
- A first startup check failed when ASP.NET Core could not persist a data protection key in the profile. The test host now selects an isolated per-run HOME key directory using the framework's instance setting. This is a local process. The framework warns that these temporary keys lack XML encryption at rest. Keep the results directory private. The runner removes generated key files and its temporary PFX on normal disposal. A separate successful smoke check exercised 100 operations and 140 requests with zero unexpected failures. Neither startup checks nor smoke samples enter the results.

## Reproduction

Run from a clean Windows checkout containing [the test runner](../../tests/Performance/) with the pinned SDK and restored packages. Use an idle host, close unrelated workloads and run from the repository root. The application revision below is the current checkout. To compare against the recorded application, first confirm its product files match the revision above.

```powershell
$ErrorActionPreference = 'Stop'
$revision = git rev-parse HEAD
if ($LASTEXITCODE -ne 0) { throw 'Cannot determine revision' }
$changes = git status --porcelain -- src global.json Directory.Build.props
if ($LASTEXITCODE -ne 0 -or $changes) { throw 'Check product sources' }
$publish = Join-Path 'TestResults/CIHD-37' ([guid]::NewGuid().ToString('N'))
dotnet publish src/CampusITHelpDesk.Web -c Release -o $publish
if ($LASTEXITCODE -ne 0) { throw 'Publish failed' }
dotnet build tests/Performance -c Release
if ($LASTEXITCODE -ne 0) { throw 'Runner build failed' }
$runner = 'tests/Performance/bin/Release/net10.0-windows/Performance.dll'
dotnet $runner smoke $publish $revision
if ($LASTEXITCODE -ne 0) { throw 'Inspect smoke output' }
dotnet $runner measure $publish $revision
if ($LASTEXITCODE -ne 0) { throw 'Inspect individual run evidence' }
```

The runner binds a fresh local port, pins the temporary certificate, creates random credentials in memory and uses a dedicated database per run. It never targets an existing service. Keep all raw outputs under the ignored `TestResults/CIHD-37/` path. CI builds the runner. Timed measurements are a separate controlled activity.

## Dataset and isolation

[ReferenceData.cs](../../tests/Performance/ReferenceData.cs) applies EF migrations and uses the domain methods for creation, classification, assignment, start, resolution and closure. One seed file is copied into each new run directory and checked against the same SHA-256 before the server starts. Each series generates new IDs, timestamps, password hashes and credentials.

| Before startup | Contents |
| --- | --- |
| Accounts | 40 requesters including one inactive account, 8 technicians, 2 coordinators |
| Tickets | 150 unassigned Open, 500 Assigned, 100 In Progress, 150 Resolved, 100 Closed |
| Classification | All 6 categories, 3 impacts and 4 priorities |
| Response | Overdue tickets and initial responses both before and after the applicable deadline |
| History | 5,000 entries including 675 priority changes and corresponding deadline changes |
| Reopening | 75 Resolved tickets inside 72 hours and 75 beyond it. The normal automatic closure worker remains enabled. |

## Measurement method

[VirtualUser.cs](../../tests/Performance/VirtualUser.cs) logs in 20 clients with separate cookie jars before warm-up. Twelve requesters rotate through list, detail and creation. Four technicians alternate reads with start-work and resolution on disjoint assigned ticket queues. Four coordinator sessions share two accounts and read the operational dashboard. No expected rejections or intentional version conflicts are configured.

Each round submits 20 operations concurrently, waits for the last completion, then waits one second. The closed workload therefore includes synchronization time for faster clients. Each round has six lists, six details, four dashboards, two creations and two workflow updates. This measures paced latency under the specified mix. It does not estimate maximum throughput.

The timer covers request submission through complete buffered responses and content checks. Writes include the form GET, antiforgery token and version handling where required, POST, expected redirect and final GET with a success marker. Login redirects and unexpected pages cannot pass as successful writes. Every failed sequence stops on its first unexpected request. Failure percentage uses attempted HTTP requests as the denominator. All timed operations, including failures, enter nearest-rank p95 per group. Availability is observed through responses in every round and server process survival, with no independent continuous uptime probe.

[Program.cs](../../tests/Performance/Program.cs) excludes the 60-second warm-up and measures at least 300 seconds and 50 complete rounds, giving at least 100 samples in the smallest group. Both phases include their final pacing interval. Each run must meet the limits independently. The report separates warm-up growth from measured growth.

## Evidence

Executed on 15 December 2026 (UTC+03:00). Local evidence directory relative to the repository root is `TestResults/CIHD-37/measure-20261215-134121-2e024cee862f473fa4fbe14b77b4e383/`. The retained `environment.json` contains the build identifiers. Each `run-N/` contains `rounds.jsonl` with timestamped per-user samples, `summary.json` with median, p95, maximum, counts and outcome, and separate local process logs. Raw records are excluded from Git.

The secondary calculation used the raw rounds to check participant IDs, growth, request totals, sample counts and nearest-rank p95 against the three summaries. The table identifies the original records by SHA-256.

| Record | SHA-256 |
| --- | --- |
| Seed database | `bb8c4fe8501759941242e83cbf58aba6440fbab66c003dec9249a4b0c0d7887c` |
| Web assembly | `c060822963fad199b57cc3a382430ebd2af86982586e1a258509ab9ad5644b8b` |
| Load driver | `ffdb8d520047b52002b3c616a1f362588fffb6f06d45c150f27af3ef78ad74ba` |
| Run 1 raw rounds | `81c97e45cc62bd98bc277818816ad5bb6829bbd90fe72f8f2a7732dc7a3203ec` |
| Run 2 raw rounds | `5f2227a463697dede54a483e5c34218b405ce8a60680945fa2ae5ac60dcf48c3` |
| Run 3 raw rounds | `a90f549fbf33dd9023c184bca458e82bae047b75fa2297870a9b89892d3123b1` |
| NVT-01-evidence.zip | `1ad7e80bade6ad6ab7009379c29ae37cf061094af580f6331feef264b02259d7` |

The local archive contains the environment record, three summaries and three sets of raw rounds. It excludes databases, session data, private keys and server logs. The failed startup log is retained separately in `TestResults/CIHD-37/smoke-20261215-133934-03555c76ef464a9ea32b9af1afb3abb8/run-1/server.log`. No independent reviewer participation is inferred from a second calculation.
