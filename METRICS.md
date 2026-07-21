# jscpd Metric Coverage Guide

This repository intentionally contains duplicated C# code so jscpd JSON output can support all seven classification metrics.

## 1. Multi-Point Failure Probability

**Clone groups:**
- `UserValidator` / `AccountValidator` / `ProfileValidator` / `ValidationHelpers`
- `PaymentProcessor` / `RefundProcessor` / `SettlementProcessor`
- `OrderService` / `InvoiceService` / `FulfillmentService`
- `TraceLogger` / `OrderLogger` / `AuditLogger`

**jscpd fields:** `statistics.formats.csharp.total.clones`, per-file `clones`

## 2. Redundancy Localization

**jscpd fields:** `duplicates[].firstFile.name`, `start`, `end`, `secondFile`

## 3. Structural Cleanliness Score

**jscpd fields:** `statistics.total.percentage`, `percentageTokens`

## 4. Test Suite Streamlining

**Scope:** `tests/` directory

**Clone pairs:**
- `UserValidatorTests` / `AccountValidatorTests`
- `PaymentProcessorTests` / `RefundProcessorTests`
- `OrderServiceTests` / `InvoiceServiceTests`

## 5. Abstraction Potential

Large clone blocks (15–35 lines) in validators, processors, and loggers indicate extract-method / shared-base-class opportunities.

**jscpd fields:** `duplicates[].lines`, `duplicates[].fragment`

## 6. Regression Focus Mapping

Files with highest `clones` and `duplicatedLines` in statistics should be prioritized for regression testing.

Use `--blame` to add author attribution.

## 7. Synchronization Verification

1. Generate baseline JSON report
2. Refactor one clone group into `src/Shared/`
3. Re-run jscpd
4. Verify `clones` count decreases and `duplicates[]` shrinks

This proves duplicate blocks stay in sync after maintenance.
