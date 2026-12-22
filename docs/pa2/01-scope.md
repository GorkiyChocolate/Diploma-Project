# DevInit

## PA2  /  Project Plan, Requirements and Design

Capstone Project 2026   •   6B06102 Software Engineering   •   Week 4

Development of a CLI-Oriented Platform for Infrastructure Configuration Management with Support for Declarative Generation, Versioning, and Distribution

## Design review brief

A developer should be able to generate files on a laptop with no network access. A team should also be able to share a particular recipe version and reproduce the same inputs. The design separates these tasks so that a registry outage cannot interrupt a local build.

|Team member|Responsibility and review deliverable|
|---|---|
|Kuanysh Beibarys|Rust CLI, offline generation, compatibility fixtures and file safety|
|Piriev Erkhan|ASP.NET Core API, PostgreSQL, version integrity and access tests|
|Zhumasheva Akerke|React interface, user journeys and catalogue integration|

Supervisor — Kashkimbayeva Nurzhamal Meyrkulovna, PhD

## Evidence boundary

Main repository [1], revision 27f96636a1acd20a1369e336606705cbccf798b9. The CLI manifest identifies 1.0.0-rc.3. The React application contains sample services and authentication requests. The server entry point configures Npgsql, JWT and MapAuthRoute. Publication, private sharing and online retrieval below are design targets. No production deployment is in scope.

Status — team review draft. Estimates are planning assumptions. Supervisor comments and integrated test results remain outstanding.

