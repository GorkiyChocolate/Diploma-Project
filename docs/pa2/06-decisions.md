# 5   Architecture decisions

## ADR-01   Keep generation on the workstation

Status — reflected in the current CLI. FR-01, FR-02 and NFR-01 require a usable offline path. The Rust executable resolves local inputs, validates them and writes files locally. A server-side compiler would simplify rolling out fixes but would require uploading project input. A second implementation in React would introduce two parsers to maintain.

Consequence — different client releases may emit different outputs. Record the CLI version alongside the fixture and compare only runs from the same build. Revisit if a shared execution environment becomes a requirement.

## ADR-02   Preserve immutable recipe versions

Status — proposed for #14 and #15. FR-06 and FR-07 require stable retrieval. Store metadata separately from immutable payload rows and enforce uniqueness in PostgreSQL. A mutable JSON document per service costs less storage but loses reproducibility. A Git repository per service would retain history at the cost of coordinating permissions across two systems.

Consequence — old payloads consume space. Track growth monthly. A correction creates a new version. AT06 must include concurrent inserts so that an application-only uniqueness check cannot mask a race.

## ADR-03   Validate a versioned response before use

Status — experimental, issue #29. The API provides serviceName, version, schemaVersion and an object-valued config. A client validates identity and schema before converting fields. Returning raw Compose text is simpler for Compose alone but ties all consumers to that format.

Consequence — both teams maintain compatibility fixtures. A new schema needs an explicit reader. Until then, the client should explain the unsupported version and leave the project unchanged. See AT07 and the proof of concept.

