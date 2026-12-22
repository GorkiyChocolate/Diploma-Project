# 6   Proof of concept and UX

## Risk under test

Can a pinned service survive transfer from the proposed API envelope into local generation without changing the image or accepting an unknown format? The experiment uses a deliberately small image-only subset. It covers neither the complete Rust recipe schema nor a live server.

Run python3 docs/pa2/contract.py -v from the project root. The sample carries serviceName redis, version 7, schemaVersion 1 and config.image redis:7. The converter returns a services list with one named entry.

Observed — two Python tests passed. One accepted the sample. Seven subcases rejected a changed version, wrong service, unknown schema, empty object, encoded string, extra command or malformed image. These checks establish the conversion rule only.

## Integrated demonstration

With Python 3, Cargo, Rust 2024 support and dependencies available, run python3 docs/pa2/smoke.py. It runs cli/tests/cli_file_tests.rs, builds devinit, converts the fixture and invokes check, compile --dry-run and compile in a temporary folder. It checks the image and refusal to replace a modified file. Execution is pending because Cargo was unavailable.

## Proposed browser wireframes

|Catalogue  /  #27|Publish  /  #28|Private workspace  /  #26|
|---|---|---|
|Search [redis]   [Find]|Name [redis]   Version [7]|Team [Example team]|
|Redis  7   [Details]|Image [redis:7]   [Preview]|redis-dev   [Members]|
|[Copy version]|[Publish version]|[Remove member]|
|Empty state — No matches|Conflict — Choose a new version|Denied — Request access|

The visitor searches and copies the exact version. The publisher signs in, previews the change and receives either a saved version or a conflict. The owner removes a member and verifies that the next request fails.

