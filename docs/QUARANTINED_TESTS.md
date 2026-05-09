# Quarantined Tests Policy

Plan workstream H4 (cozy-gliding-pinwheel.md).

## Principle

**CI is green-or-fail.** Failing tests must either be fixed or skipped via the xUnit
`[Fact(Skip = "...")]` / `[Theory(Skip = "...")]` attribute with a linked GitHub issue.
Tolerated-but-unmarked failures are forbidden — they hide regressions inside the noise.

## How to Quarantine a Test

When a test is failing for a reason that is not yet ready to fix (API drift, environment
dependency, parked feature):

1. **Open a GitHub issue** in the repository that owns the test.
   - Title: `Test failure: <fully qualified test name>`
   - Label: `quarantined-test`
   - Body: failure mode, stack trace, hypothesis, link to last green run.

2. **Apply `Skip` to the test attribute** with the issue ID:
   ```csharp
   [Fact(Skip = "GH-1234: API diverged from OGA package version")]
   public async Task Should_Generate_When_PromptIsValid()
   {
       // …
   }
   ```
   For theories:
   ```csharp
   [Theory(Skip = "GH-1234: see issue")]
   [InlineData(...)]
   public void Should_Compute_When_InputValid(...) { … }
   ```

3. **Reference the issue from the production code** if a `// TODO`-style breadcrumb is
   useful for the next maintainer.

4. **Track the quarantine list** — issues labeled `quarantined-test` are reviewed at the
   release-readiness checkpoint. Tests that have been skipped longer than two release
   cycles either get fixed or get deleted.

## What NOT to Do

- **Do not** suppress failing tests via `[Fact]` removal, `Assert.True(true)` stubs, or
  `try/catch` around the assertion.
- **Do not** widen CI tolerance thresholds (per-suite pass-rate floors, allowed-failure
  counts) to mask failures. The reusable workflow `_reusable-dotnet-test.yml` enforces
  zero-failure exit; do not edit it to lower that bar without an explicit decision logged
  in this repo.
- **Do not** mark a test `[Fact(Skip = "TODO")]` without a linked issue. `Skip` reasons
  must reference a tracking artifact.

## Inventory Workflow

For audits that surface a batch of pre-existing failures (the typical onboarding case):

1. Run `dotnet test` locally and capture every `Failed` test fully-qualified name into a
   working list.
2. Open one issue per FQN with the standard label.
3. Apply `Skip` attributes to each test in a single PR per repository, referencing the
   issue IDs.
4. Link the inventory PR back to a parent tracking issue summarizing the batch.

## Why Not Just Fix Them?

Fixing is preferred. Quarantine is the *honest second-best* when the fix requires work
that isn't on the current critical path. The cost of leaving tests failing-but-unmarked
is operational risk #1: every new genuine regression hides among the existing failures.

## Related

- Plan: `Ouroboros-v2/cozy-gliding-pinwheel.md` — workstream H.
- Architecture deep-dive: `Ouroboros-v2/docs/architecture/DEEP_DIVE_FINDINGS.md` §9.
