# 4   Publication and retrieval

## Proposed relational model

![domain](diagrams/domain.svg)

Figure 4. A recipe has one owner, either a team or a person. Membership pairs account and team IDs. Version has a unique (recipe ID, version) key, schema version and payload. Downloads reference the exact version. Keeping only the latest payload would prevent AT07. This is a target model for #14, #19 and #20.

## Interaction order for an exact version

![sequence](diagrams/sequence.svg)

Figure 5. After publication succeeds, the CLI requests a pinned version. The server checks visibility before returning it. Unknown schemas stop conversion before any file write. Falling back to latest would introduce silent drift. See #15 and #29.

## Deployment boundaries

![deployment](diagrams/deployment.svg)

Figure 6. The browser receives React assets and uses VITE_API_URL. The server reads its own connection settings. A shared filesystem between server and laptop would sacrifice offline use. Local environment work is tracked in #18.

