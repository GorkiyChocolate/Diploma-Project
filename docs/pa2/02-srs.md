# 1   Requirements and acceptance

Each row is a backlog item. M means mandatory for the core demonstration and S means a secondary feature. AT numbers identify acceptance tests. C denotes CLI, B backend and F frontend. The last column gives the proposed owner and related GitHub issue.

|ID / rank|Required behaviour|Acceptance test and pass condition|Owner|
|---|---|---|---|
|FR-01 M|Validate compile.yaml locally.|AT01 Accept Redis 7. Reject a missing input with nonzero exit and no Compose file.|C #4|
|FR-02 M|Preview and generate Compose.|AT02 Preview lists the target without writing. Compile produces a service with image redis:7.|C #4|
|FR-03 M|Generate selected Kubernetes and CI files.|AT03 For a valid deployment and GitHub job, parse both files and match image and job to the fixture.|C #7|
|FR-04 M|Authenticate a web user.|AT04 Valid account opens a session. Wrong password shows an error and grants no session.|B/F #13|
|FR-05 M|Find public services.|AT05 Search redis against a seeded API. Display its version and exclude private matches.|F #27|
|FR-06 M|Publish a fixed version.|AT06 Publish once, retry the same key with altered data. Reject the retry and preserve the original.|B #14|
|FR-07 M|Retrieve an exact recipe.|AT07 Request Redis 7 while 8 exists. Return 7 and generate redis:7. Missing version fails explicitly.|B/C #15|
|FR-08 S|Share a private configuration.|AT08 A member reads the record. Remove membership and deny the next request.|B/F #19, 22, 26|
|FR-09 S|Edit and preview a recipe.|AT09 Empty image blocks submission. A valid edit shows a preview and the saved version.|F #28|
|FR-10 S|Show popular services.|AT10 Seed two public items with 2 and 5 downloads. Show 5 first, omitting private items.|B/F #20, 24|

