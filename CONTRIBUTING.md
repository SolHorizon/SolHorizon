# Contributing, Security Audits & Beta Feedback

Thank you for testing and auditing **SolHorizon**! While the UI and proprietary AI/exit orchestrator remain compiled binaries, the entire **`SolHorizon.Core/`** security, DPAPI vault, wallet, Jupiter swap routing/signing, and RugCheck safety module is **open source** in this repository and compiled transparently by **GitHub Actions** (`.github/workflows/build-core.yml`).

## How You Can Help
1. **Audit `SolHorizon.Core/` & Verify SHA-256 Builds:** Inspect the source files inside [`SolHorizon.Core/`](https://github.com/SolHorizon/SolHorizon/tree/main/SolHorizon.Core) and compare the GitHub Actions SHA-256 fingerprint (`E2E648D992445D2A787F1393CBCDE4F36FFF5A4C630A807C2C954F10169ECD01`) against the `SolHorizon.Core.dll` installed on your machine.
2. **Report Bugs & Edge Cases:** Open a **[Bug Report](https://github.com/SolHorizon/SolHorizon/issues/3)** with your Windows 10/11 version, active mode (`Paper` vs. `Live SOL`), and relevant lines from the **Live Bot Telemetry** or `Show Rejected` reason.
3. **Share Paper Mode Strategy Results:** Export your CSV trade log (`📊 Export Trade CSV`) and share your strategy parameters (AI score threshold, Take-Profit, Trailing Drop, Breakeven Lock, Hold Time) and `SESSION STATS` win rate in **[GitHub Issues](https://github.com/SolHorizon/SolHorizon/issues/2)**.
4. **Suggest New Features:** Have an idea for a new RugCheck filter, DEX feed, or exit rule? Open an issue or email **solhorizonapp@proton.me**.

> **Security Reminder:** Never paste API keys, RPC URLs with embedded keys, or burner wallet private keys in public issues or comments.
