# 9   Risk register

Expected cost equals likelihood over six weeks multiplied by recovery cost. Value rework at an assumed 2,000 KZT per person-hour. Impact is high for data loss, disclosure or a blocked demonstration and medium for recoverable delays. These are planning estimates.

|ID / owner|Event and trigger|P / impact|Cost / expected KZT|Response|
|---|---|---|---|---|
|R1 C|API returns incompatible recipe in AT07.|35% high|24,000 / 8,400|Freeze fixtures in W5. Reject unknown schemas and retain the last valid input.|
|R2 B|Concurrent publishes create conflicting rows.|20% high|16,000 / 3,200|Add unique key and concurrent insert test. Roll back failed transaction.|
|R3 C|Repeat compile changes a protected file.|10% high|30,000 / 3,000|Run sentinel test on every build. Block release and restore fixture.|
|R4 B|Private item appears in another account.|15% high|40,000 / 6,000|Check ownership on read and search. Disable sharing pending a clean AT14.|
|R5 F|Live catalogue misses W7 demo.|30% medium|20,000 / 6,000|Validate against agreed examples. Label sample data and postpone ranking.|
|R6 B|Hosting exceeds free allowance.|25% medium|12,000 / 3,000|Review usage weekly. Stop paid experiments and switch to local PostgreSQL.|
|R7 F|Too few volunteers complete both methods.|30% medium|10,000 / 3,000|Schedule reserve sessions. Report incomplete pairs separately.|

Expected exposure is 32,600 KZT, including 3,000 KZT in expected direct hosting cost. Review probabilities each sprint. If R1 and R5 occur together, reassess overlapping rework before allocating extra hours.

