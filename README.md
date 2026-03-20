# ModularApp — StormBoard Topology Test Fixture

> **This is NOT a real application.** It is a synthetic test repository designed for StormBoard's Discovery mode topology detection testing.

## Purpose

This repository is a test fixture that should be detected as a **Modular Monolith** topology by StormBoard's `ITopologyDetectionEngine`.

## Expected Detection Signals

- **6 projects** in a single solution — characteristic of a modular monolith (too many for a simple monolith, too few and tightly coupled for microservices)
- **Domain-focused namespace trees**: `ModularApp.Orders.*` and `ModularApp.Inventory.*` represent distinct bounded contexts within a single deployable
- **Shared infrastructure**: `ModularApp.Common` referenced by multiple domain modules, and `ModularApp.SqlServer` as shared persistence — hallmarks of modular monolith over microservices
- **Clear domain vs. infrastructure separation**: Domain logic in module projects, persistence in a shared SqlServer project, API surface in a single WebApi project
- **Single WebApi entry point**: One host process serving all modules (not separate deployables)
- **Single shared DbContext**: All modules persist through one database context (not per-module databases)

## Project Structure

| Project | Types | Role |
|---------|-------|------|
| `ModularApp.Domain` | 10 | Shared domain primitives, entities, and value objects spanning Orders and Inventory |
| `ModularApp.Orders` | 8 | Order-specific domain logic, handlers, and services |
| `ModularApp.Inventory` | 8 | Inventory-specific domain logic, handlers, and services |
| `ModularApp.SqlServer` | 6 | EF Core DbContext, repositories, and data entities |
| `ModularApp.WebApi` | 5 | Minimal API endpoints, Program.cs, middleware |
| `ModularApp.Common` | 3 | Shared abstractions (IRepository, IUnitOfWork, Result) |

**Total: ~40 types**

## Usage

This repo is meant to be cloned/referenced by StormBoard's topology detection integration tests. It is public and contains no secrets or proprietary code.

## Companion Test Repos

This repo is part of StormBoard's topology detection test suite:

| Repo | Expected Topology |
|------|------------------|
| [discovery-testbed-monolith](https://github.com/thurley1/discovery-testbed-monolith) | Monolith |
| **[discovery-testbed-modular-monolith](https://github.com/thurley1/discovery-testbed-modular-monolith)** | **ModularMonolith** |
| [discovery-testbed-multi-service](https://github.com/thurley1/discovery-testbed-multi-service) | MonorepoMultiService |
| [discovery-testbed-white-label-dirs](https://github.com/thurley1/discovery-testbed-white-label-dirs) | WhiteLabelDirectories |
| [discovery-testbed-white-label-branches](https://github.com/thurley1/discovery-testbed-white-label-branches) | WhiteLabelBranches |
| [discovery-testbed-micro-orders](https://github.com/thurley1/discovery-testbed-micro-orders) | Microservices (3-repo set) |
| [discovery-testbed-micro-customers](https://github.com/thurley1/discovery-testbed-micro-customers) | Microservices (3-repo set) |
| [discovery-testbed-micro-inventory](https://github.com/thurley1/discovery-testbed-micro-inventory) | Microservices (3-repo set) |
