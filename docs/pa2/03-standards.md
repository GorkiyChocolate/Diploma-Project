# 2   Quality targets and standards

|ID / rank|Quality target|Acceptance test|
|---|---|---|
|NFR-01 M|Offline availability|AT11 Disable networking after build. All 10 packaged Redis runs must succeed without a token.|
|NFR-02 M|File preservation|AT12 Replace output with a sentinel. Compile without force must fail and leave identical bytes.|
|NFR-03 M|Repeatability|AT13 Generate in 10 clean folders using one build. All Compose files must match byte for byte.|
|NFR-04 M|Access isolation|AT14 With two unrelated users, deny all 20 cross-account reads and exclude private data from search.|
|NFR-05 S|Local response time|AT15 On the reference host, the 29th sorted duration of 30 warm checks must be at most 2 seconds.|

## Applicability review

ISO/IEC/IEEE 29148:2018 [2]. FR-02 separates preview from its observable output. AT02 checks both stages. NFR-02 defines a failure condition observable by comparing file bytes. On a change, update the affected ID, test fixture and backlog link together. Reviewers should reject requirements without a measurable outcome.

ISO/IEC/IEEE 42010:2022 [3]. Developers need offline availability, maintainers need clear interface ownership and publishers need stable identities. The context, component and data views address these concerns respectively. The version key in the data view must also appear in the retrieval scenario and AT07. These mappings are selective guidance, with no certification claim.

Kazakhstan applicability [4]. Account identifiers and team membership warrant review under the national personal data law. Use synthetic records during evaluation. Before using real accounts, ask the supervisor to confirm the applicable national standards, processing basis, storage and retention constraints. Record the response in the review log.

