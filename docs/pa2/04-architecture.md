# 3   Architecture and responsibilities

## System context

![context](diagrams/context.svg)

Figure 1. The developer owns the local files. The remote registry is optional for generation. A hosted compiler would make file creation depend on connectivity. See cli/src/main.rs and FR-01–03.

## Use cases

![cases](diagrams/cases.svg)

Figure 2. Local actions require no identity. Publishing and sharing require an account. This limits the sign-in flow in frontend/src/App.tsx to protected work instead of gating local commands. See FR-04–08.

## Components

![components](diagrams/components.svg)

Figure 3. Solid edges show the source-level design. Dashed edges represent planned integration. Only the server owns database access. Direct browser access to PostgreSQL would duplicate policy checks. See backend/Program.cs and issues #14–16.

