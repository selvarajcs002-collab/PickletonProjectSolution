# PickletonProjectSolution

This repository contains the solution for the Pickleton platform.

## Branching Strategy

This project follows a structured branching model:
- **`master`**: Main production branch. Protected. Only authorized merges via Pull Requests are allowed.
- **`develop`**: Main development branch. All feature branches should merge here. Default branch for PRs.
- **`test`**: QA and staging branch. Code from `develop` is merged here for testing before production release.

## Getting Started

1. Clone the repository.
2. Checkout the `develop` branch: `git checkout develop`.
3. Restore dependencies: `dotnet restore`.
4. Build the project: `dotnet build`.

## Contributors

- Project Owner (Main Admin)
- Developers
