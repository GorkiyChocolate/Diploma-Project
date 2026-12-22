# 7   Verification and evaluation

## Baseline fixed before collection

Compare manual authoring from a blank directory using the same reference documentation with writing compile.yaml and running DevInit. Use a Redis-only service, a web service with a port and a web plus database project. Give both methods identical image, port and output specifications. Never deploy generated infrastructure.

Plan for six consenting volunteers. Three start manually and three start with DevInit. Each completes all three tasks both ways using equivalent renamed fixtures. Record 36 attempts under anonymous codes. Cap attempts at 15 minutes and report timeouts separately.

|Measure|Collection and decision rule|
|---|---|
|Correctness|Parse YAML and check service names, images, ports and required files against a fixed manifest. Count fully correct attempts out of 18 per method.|
|Completion time|Measure from task reveal to first passing validation. For paired successes, report median percentage reduction, 100 × (manual − CLI) / manual. Target at least 25% with no lower success count.|
|Safety|AT11–14 must have zero violations. Record failures separately even if the speed target is reached.|
|Performance|AT15 uses one Linux x86-64 host, 4 CPU cores, 8 GB RAM, local SSD and a warm cache. Exclude compilation. Record the actual host and tool versions.|
|API and UI|Use a reset test database and two synthetic accounts. Run AT04–10 and AT14. Capture HTTP status, redacted body, expected result and actual result.|

## Evidence and limitations

For each attempt log task, method, order, elapsed seconds, errors, pass flag and build revision. Review failures before aggregating. Learning effects and a small convenience sample limit generalisation. If fewer than six valid pairs remain, report descriptive results only. No participant results have been collected for this plan.

