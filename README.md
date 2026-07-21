# jscpd C# Metrics Lab

Purpose-built C# sample repository for evaluating **jscpd** against seven code-duplication classification metrics.

## Structure

```
src/
  Billing/     Payment, refund, settlement processors + audit logger
  Orders/      Order, invoice, fulfillment services + order logger
  Users/       User, account, profile validators
  Shared/      Reference helpers (also duplicated elsewhere on purpose)
tests/
  Billing.Tests/
  Orders.Tests/
  Users.Tests/
```

## Run jscpd

```bash
npx jscpd . --formats-exts csharp:.cs --blame --reporters json,html --output ./reports
```

## Metric mapping

| # | Technique | Metric | jscpd field / usage |
|---|-----------|--------|---------------------|
| 1 | Defect Propagation Risk Detection | Multi-Point Failure Probability | `statistics.total.clones` across multiple files/modules |
| 2 | Refactoring Identification | Redundancy Localization | `duplicates[].firstFile` / `secondFile` line ranges |
| 3 | Code Quality Assessment | Structural Cleanliness Score | `statistics.total.percentage` |
| 4 | Test Maintenance Reduction | Test Suite Streamlining | Run on `tests/` folder separately |
| 5 | Refactoring Opportunity Detection | Abstraction Potential | `duplicates[].lines` + `fragment` size |
| 6 | Risk-Based Testing Prioritization | Regression Focus Mapping | Per-file `clones` + `--blame` author data |
| 7 | Maintainability Testing | Synchronization Verification | Compare two JSON reports before/after refactor |

## Expected results

- **20+ C# files** scanned fully
- **Multiple cross-file clones** in `src/` and `tests/`
- **Duplication percentage** typically **25–45%** (intentional)

## Synchronization verification workflow

```bash
npx jscpd . --formats-exts csharp:.cs --reporters json --output ./reports/baseline
# refactor duplicated blocks into shared helpers
npx jscpd . --formats-exts csharp:.cs --reporters json --output ./reports/after-refactor
# compare clone counts: after-refactor should be lower
```

## License

MIT
