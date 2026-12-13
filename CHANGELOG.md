# Changelog

All notable changes to **SolHorizon** (Windows 10/11 x64) are documented in this file.

---

## [v1.0.2](https://github.com/SolHorizon/SolHorizon/releases/tag/v1.0.2) — 2026-12-13

### Added
- **2-Tier Pre-Buy Screener Cards:** Redesigned the live pool screener into unified 2-line cards with vertically merged `DEX` and `Symbol` columns, a persistent Line-2 sub-header bar (`↳ AI Score`, `AI Verdict & Momentum Summary`, `Mint`), and a dynamic empty-state guide overlay.
- **AI Score Color-Coding (`≥8/10` vs `≤7/10`):** Approved setups (`≥8/10`) highlight in lime (`#69F0AE`) with a subtle dark-green row tint, while skipped setups (`≤7/10`) highlight in warm orange (`#FFB74D`) with a subtle dark-orange row tint.
- **1-Click Mint Address Copy & Toast Alerts:** Compact `6...6` Mint links across both tables copy the full 44-character token mint address on click and display a floating green confirmation pill.
- **Custom Dark-Mode Dialog System (`DarkDialog`):** Replaced native Windows `MessageBox` popups across all windows with themed dark-mode dialogs (`#181B21`), color-coded status badges, keyboard shortcuts (`Enter`/`Esc`), and clear action labels (`Current Session` vs. `All-Time History`, `Sell & Close`).

### Improved
- **Warm Dark-Gold Grid Theme & Live PnL Styling:** Updated both data grids to a warm dark-gold palette (`#1B1A15` canvas, `#232119` headers, `#2E2A1E` active row selection), highlighted `Symbol` in bold yellow (`#FFFFE600`), and styled `PnL ($)` and `PnL (%)` in bold lime/orange so live trade direction stays readable even when a row is selected.
- **True Numeric Sorting & Thousands Separators:** Bound all numeric columns (`5m B/S`, `Holders`, `LP Lock`, `Entry`, `Current`, `Invested`, `Value`, `PnL`, `Hold`) to numeric sort paths, added `#,##0` thousands formatting, enforced single-row selection (`SelectionMode="Single"`), and locked column widths to preserve 2-tier alignment.
- **Thread-Safe Mid-Session CSV Exports:** Added `_csvFileLock` synchronization and `_isDialogOpen` rapid-click protection so users can safely export CSV analytics while the bot is running without risking file collisions or accidental log wipes.

---

## [v1.0.1](https://github.com/SolHorizon/SolHorizon/releases/tag/v1.0.1) — 2026-12-08

### Fixed
- **`.NET 10` JSON Serialization:** Resolved a `.NET 10` reflection/serialization issue in Google Gemini AI batch candidate scoring.
- **Native Windows Installer:** Packaged SolHorizon as a self-contained `.NET 10` Windows x64 `.msi` installer (`SolHorizon-Setup.msi`) with built-in EULA and zero external runtime prerequisites.

---

## [v1.0.0](https://github.com/SolHorizon/SolHorizon/releases/tag/v1.0.0) — 2026-12-05

### Added
- **5-DEX Real-Time Discovery:** Automated 60-second discovery across PumpSwap, Raydium, Raydium-CPMM, Meteora-DLMM, and Meteora-Pool plus DEX Screener live feeds.
- **Pre-Buy Safety & RugCheck Shield:** Automatic blocking of active Mint/Freeze authorities, LP lock `< 90%`, Top 10 holder concentration `> 85%`, FDV/Liquidity ratio `> 18x`, and heavy 5m sell pressure.
- **Google Gemini AI Scoring (`8–10/10`):** Momentum and context evaluation prior to trade execution.
- **WebSocket & 2s Live Exit Engine:** Trailing Take-Profit, Breakeven Lock, Stop-Loss, Stagnant Rotation Eviction, and automatic SPL / Token-2022 rent reclamation (`~0.00204 SOL` per closed account).
- **Paper Mode & Local DPAPI Security:** Risk-free simulated trading mode, local Windows DPAPI encryption for API/burner keys, and Excel-ready CSV trade log exports.
