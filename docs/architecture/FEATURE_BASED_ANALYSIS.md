# Ouroboros Build — Feature-Based Architecture Analysis

> **Generated:** 2026-05-09
> **Layer:** Infrastructure (orthogonal to the foundation/engine/app dependency hierarchy)
> **Branch:** `claude/feature-architecture-analysis-HU81R`
> **Note:** AI-generated. Verify findings against source before acting.

---

## 1. Executive Summary

`ouroboros-build` is the **build & CI/CD meta-repository** for the Ouroboros project family. It explicitly contains **zero application code**. Its job is to be the *parent class* of all sibling repos:

- Shared MSBuild configuration (`Directory.Build.props`, `.editorconfig`, `coverlet.runsettings`, base Stryker config).
- Reusable GitHub Actions workflows that the three sibling repos (`ouroboros-foundation`, `ouroboros-engine`, `ouroboros-app`) call via `workflow_call`.
- Shared test infrastructure (`Ouroboros.TestKit` mocks/builders, `Ouroboros.TestKit.BDD` Reqnroll step definitions).
- AI agent definitions for code review and PR/issue triage.

This repo is consumed by every sibling as the `.build/` git submodule — sub-repos `Import` its `Directory.Build.props` and reference its workflows by `@main`.

---

## 2. Architectural Position

```
ouroboros-build  (THIS REPO — infrastructure only)
        │
        ├── consumed by ─▶ ouroboros-foundation (.build/ submodule)
        ├── consumed by ─▶ ouroboros-engine     (.build/ submodule)
        ├── consumed by ─▶ ouroboros-app        (.build/ submodule)
        └── consumed by ─▶ Ouroboros-v2         (.build/ submodule)
```

It is **orthogonal** to the application dependency graph (foundation → engine → app). It does not depend on any sibling and is not depended on at runtime by anything — only at build/CI time.

---

## 3. Feature Inventory

### 3.1 Shared MSBuild Configuration (`build/`)

| File | Purpose |
|---|---|
| `Directory.Build.props` | Global properties imported by every `.csproj` in every sibling repo: `<EnforceCodeStyleInBuild>`, `<EnableNETAnalyzers>`, `<RunAnalyzersDuringBuild>`, `<AnalysisLevel>latest</AnalysisLevel>`, nullable enabled, implicit usings enabled, SonarAnalyzer.CSharp 10.19.0 reference, GlobalUsings, etc. |
| `.editorconfig` | Code style: 4-space C# indent, LF line endings, `var` rules tightened in foundation/engine, modifier ordering, expression-bodied members, brace styles, hundreds of Sonar rule severities downgraded to `suggestion` |
| `coverlet.runsettings` | Coverlet (Cobertura/LCOV) coverage configuration |
| Base Stryker config | Shared mutation-test thresholds: high=80, low=60, break=50 |

Sibling consumption pattern (from `README.md`):

```xml
<Project>
  <Import Project="$(MSBuildThisFileDirectory)..\.build\build\Directory.Build.props"
          Condition="Exists('$(MSBuildThisFileDirectory)..\.build\build\Directory.Build.props')" />
  <PropertyGroup>
    <OuroborosLayer>Foundation</OuroborosLayer>
  </PropertyGroup>
</Project>
```

### 3.2 Reusable GitHub Actions Workflows (`.github/workflows/`)

All workflows support both `workflow_call` (called from sibling CI) and `workflow_dispatch` (manual trigger via the GitHub Actions UI).

| Workflow | Purpose |
|---|---|
| `_reusable-dotnet-setup.yml` | .NET SDK install, NuGet caching, optional MAUI workloads |
| `_reusable-dotnet-build.yml` | Build .NET projects with retry logic |
| `_reusable-dotnet-test.yml` | Run tests with coverage collection + reporting |
| `_reusable-mutation-testing.yml` | Stryker.NET mutation testing with configurable thresholds |
| `_reusable-docker-publish.yml` | Docker build + push to any container registry |
| `_reusable-update-submodule.yml` | Auto-update git submodule pointers to latest upstream commits (creates a PR) |
| `_reusable-claude-review.yml` | Claude-powered PR code review with configurable depth + custom instructions |

#### Claude AI workflows (require `ANTHROPIC_API_KEY` repo secret)

| Workflow | Trigger | Purpose |
|---|---|---|
| `claude-code-review.yml` | PR opened / updated | Automated code review on every PR |
| `claude-pr-assistant.yml` | `@claude` mention in comments | Interactive assistant for PR / issue discussions |
| `claude-issue-triage.yml` | Issue opened | Automatic categorization + triage |

Sibling consumption pattern (from `README.md`):

```yaml
jobs:
  build:
    uses: PMeeske/ouroboros-build/.github/workflows/_reusable-dotnet-build.yml@main
    with:
      projects: 'src/MyProject/MyProject.csproj'

  test:
    needs: build
    uses: PMeeske/ouroboros-build/.github/workflows/_reusable-dotnet-test.yml@main
    with:
      test-projects: 'tests/**/*.csproj'
      coverage-threshold: 60
```

### 3.3 Shared Test Infrastructure (`test-infra/`)

| Directory | Purpose |
|---|---|
| `Ouroboros.TestKit/` | Shared mock implementations + test builders consumed by every sibling test project |
| `Ouroboros.TestKit.BDD/` | Shared Reqnroll step definitions for BDD (ethics scenarios in foundation, engine.BDD, app.BDD all reuse them) |

This avoids duplicating mock chat models, fake providers, and Gherkin step bindings across three sibling test trees.

### 3.4 AI Agent Definitions (`agents/`)

Copilot / Claude agent definitions used by `_reusable-claude-review.yml` and the Claude PR assistant. These configure review depth, focus areas, and tone per agent type.

### 3.5 Documentation (`docs/`)

Contributing guides, test coverage documentation.

---

## 4. Technology Stack

| Layer | Tech |
|---|---|
| Language | C# 14 on .NET 10.0 |
| Build | MSBuild via `dotnet` CLI |
| Test framework | xUnit + NSubstitute |
| Coverage | Coverlet (Cobertura/LCOV) + ReportGenerator |
| Mutation testing | Stryker.NET (high=80%, low=60%, break=50%) |
| Package manager | NuGet |
| CI/CD | GitHub Actions reusable workflows |
| Static analysis | SonarAnalyzer.CSharp 10.19.0 |

---

## 5. Coding Conventions Enforced

From `CLAUDE.md` and `build/.editorconfig`:

- **Nullable reference types** enabled and enforced.
- **No `var` for built-in types** (`csharp_style_var_for_built_in_types = false:suggestion`).
- **Expression-bodied members** for properties / indexers / accessors only (methods only when single-line).
- **Modifier ordering**: `public,private,protected,internal,static,extern,new,virtual,abstract,sealed,override,readonly,unsafe,volatile,async`.
- **File-scoped namespaces** required.
- **Functional patterns**: `Result<T>`, `Option<T>`, Kleisli arrows (`Step<TInput, TOutput>`).
- **Immutability and pure functions** preferred.
- **Conventional Commits** for commit messages: `<type>(<scope>): <subject>` with types `feat`, `fix`, `docs`, `style`, `refactor`, `test`, `chore`, `ci`.
- **Test naming**: `Should_<Expected>_When_<Condition>`.
- **85%+ unit coverage target** (90%+ for core logic), integration tests required for cross-boundary interactions.

---

## 6. Notable Design Patterns

- **Inheritance via Import.** `Directory.Build.props` is the moral equivalent of a base class — siblings extend by overriding `<OuroborosLayer>` and adding sub-properties.
- **Single source of truth for tooling.** SonarAnalyzer version, .editorconfig rules, Stryker thresholds live here exactly once.
- **Reusable-workflow contract.** Sibling CI files become thin orchestration that just declares `uses:` + inputs.
- **Auto-update via `repository_dispatch`.** Foundation publishes a `dependency-updated` dispatch on success; downstream repos catch it via `_reusable-update-submodule.yml` and auto-create a submodule-bump PR.
- **AI as build-step.** Claude review/PR assist/issue triage are first-class, configurable workflows — not external bots.

---

## 7. Operational Notes

### 7.1 Submodule pin
Siblings include this repo as `.build/` (foundation: `git submodule add git@github.com:PMeeske/ouroboros-build.git .build`). Pin updates flow via `_reusable-update-submodule.yml`, which creates a PR rather than direct push.

### 7.2 Manual trigger surface
Each reusable workflow can be triggered from the sibling's Actions tab via `workflow_dispatch`. Useful for ad-hoc Docker publish, manual mutation runs, etc.

### 7.3 Required secrets
- `ANTHROPIC_API_KEY` — required in any sibling repo that wants Claude review/assistant/triage.
- `SUBMODULE_UPDATE_TOKEN` — required for `_reusable-update-submodule.yml` to push the PR.
- Registry credentials (`registry-username`, `registry-password`) — required for `_reusable-docker-publish.yml`.

---

## 8. Observations & Findings

### 8.1 Strengths
- **Strict separation of concerns.** Build infra never mixes with application code — the README and CLAUDE.md both lead with "this repo contains zero application code."
- **DRY at the org level.** Three sibling repos share .editorconfig, Stryker thresholds, MSBuild props, test mocks, and BDD step bindings — change once, propagate everywhere.
- **Reusable workflows are versioned with the repo.** Sibling CI files reference `@main`, so a single PR here updates all three CI surfaces.
- **AI workflows are first-class.** Code review, PR assistance, and issue triage via Claude are managed alongside .NET build — the same dependency-update flow applies.

### 8.2 Risks & Smells
- **`@main` pin.** All sibling workflows reference `@main` rather than a tagged version. A breaking change here breaks all three siblings simultaneously. A SHA pin or release tag would be safer.
- **No version metadata visible** for `Directory.Build.props` content — siblings depend on whatever the submodule pointer happens to point at.
- **Coverage / mutation thresholds defined here**, but only one sibling (foundation) explicitly publishes coverage in its README. Confirm that `coverage-threshold: 60` is actually enforced uniformly across siblings — engine's CLAUDE.md says CI requires 60% but it has 26 known failures.
- **`agents/` directory contents** are not surfaced in README beyond a one-line mention. Worth documenting which agents exist and what they review.
- **`test-infra/Ouroboros.TestKit.BDD/` shared step definitions** must remain backward-compatible across all three siblings simultaneously. No automated check for that — a foundation BDD test rename could silently break engine.BDD or app.BDD.
- **Empty `.build` file at v2 root** (the file that initially showed in the listing as `.build` of size 0) is suspicious — confirm it is the intended submodule marker and not a stray empty file.

### 8.3 Architectural Bets
- **Workflow-as-library.** Treat CI logic as code that other code links against (`uses:`) — the same way they treat `Result<T>` as a shared abstraction.
- **`@main` over tags.** Optimize for fast propagation of build improvements over reproducibility — accepts the risk that every sibling sees breaking changes simultaneously.
- **AI as first-class tooling.** PR review, issue triage, and PR conversation are all reusable workflows on equal footing with build/test/mutation.

---

## 9. Suggested Next Investigations

1. **Tag releases** (or pin SHA) so siblings can opt out of breaking changes — e.g., `_reusable-dotnet-test.yml@v1.2.0`.
2. **Document `agents/` contents** — which Claude agents exist, what they specialize in.
3. **Add a contract test** that verifies `Ouroboros.TestKit.BDD/` step definitions cover every Gherkin tag used across the three sibling `features/` directories.
4. **Verify `coverage-threshold` enforcement** is actually wired as a hard fail (not just a report) across all three siblings.
5. **Decide on the `.build` empty file at the v2 root** — submodule metadata or stray file?
6. **Add a `MAINTAINERS.md` or matrix of which sibling repos consume which workflow inputs** — when adding a new input, knowing the blast radius is valuable.

---

## 10. Reference

System-wide context: `Ouroboros-v2/docs/architecture/FEATURE_BASED_ANALYSIS.md` (same branch).
Per-layer analyses:
- `ouroboros-foundation/docs/architecture/FEATURE_BASED_ANALYSIS.md`
- `ouroboros-engine/docs/architecture/FEATURE_BASED_ANALYSIS.md`
- `ouroboros-app/docs/architecture/FEATURE_BASED_ANALYSIS.md`
