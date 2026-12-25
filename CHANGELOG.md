# Changelog

All notable changes to **SolHorizon** (Windows 10/11 x64) are documented in this file.

---

## [v1.2.3](https://github.com/SolHorizon/SolHorizon/releases/tag/v1.2.3) — 2026-12-25

### Added
- **🔓 Open-Source Security, Wallet & Swap Core (`SolHorizon.Core.dll`):**
  - Extracted all local Windows DPAPI encryption (`SecretsVault`), burner wallet key decoding & rent reclamation (`SolanaWalletManager`), non-custodial Jupiter swap routing/signing (`JupiterSwapClient`), and DEX Screener / RugCheck / pool vault verification (`MarketAndSafetyClient`) into the **100% open-source, unobfuscated `SolHorizon.Core` library** published directly in this repository (`SolHorizon.Core/`).
- **⚙️ Automated GitHub Actions Reproducible Builds & Runtime SHA-256 Tamper Lock:**
  - Added an automated GitHub Actions CI workflow (`.github/workflows/build-core.yml`) that compiles `SolHorizon.Core.dll` directly from the public repository source on every commit and publishes its official SHA-256 fingerprint (`E2E648D992445D2A787F1393CBCDE4F36FFF5A4C630A807C2C954F10169ECD01`).
  - Added a strict runtime SHA-256 integrity check inside `SolHorizon.exe` that verifies `SolHorizon.Core.dll` byte-for-byte before igniting engines—protecting traders from tampered third-party binaries while allowing anyone to audit and verify the exact DLL shipped inside the `.msi` installer.

---

## [v1.2.2](https://github.com/SolHorizon/SolHorizon/releases/tag/v1.2.2) — 2026-12-24

### Added
- **🤝 Partner & Referral Program (`33.3%` Instant On-Chain wSOL Payouts):**
  - **Holographic Partner Dashboard (`HoloReferralView`):** Accessible via the floating **`⛵ REFER & EARN wSOL`** ocean skiff on the startup horizon or inside the Holo-HUD menu (`🤝 Refer & Earn wSOL`). Verifies active Wrapped SOL (`wSOL`) token accounts on-chain via Solana RPC, auto-saves verified creator profiles via DPAPI, submits creator applications in 1 click (Email with automatic clipboard backup or pre-filled GitHub Issue), and displays live approval status and on-chain `wSOL` balances.
  - **Zero-Code Auto-Attribution & Alternating Jupiter Routing:** Creators share `https://solhorizon.github.io/?ref=YOUR_CODE`, which automatically serves the untouched official `SolHorizon-Setup-YOUR_CODE.msi` installer. On first launch, SolHorizon silently locks attribution via DPAPI, blocks self-referrals, and routes **1 out of every 3 Live SOL sell fees (`33.3%`)** directly to the partner's `wSOL` account on-chain via Jupiter.
- **📖 Chapter 7 — Partner & Referral Guide (`HoloDocsView`):** Added a dedicated chapter to the built-in Knowledge Matrix covering instant on-chain `wSOL` payouts, creator onboarding, and permanent attribution rules.

### Improved
- **Automatic `wSOL` Account Preservation in `Reclaim Rent`:** Updated `ReclaimAllEmptyRentAsync()` to vacuum zero-balance SPL and Token-2022 meme-coin accounts (`~0.00204 SOL` each) while intentionally preserving Wrapped SOL (`wSOL`) token accounts—saving repeat Jupiter swap rent overhead for all traders and ensuring approved Partner `wSOL` payouts never pause.

---

## [v1.2.1](https://github.com/SolHorizon/SolHorizon/releases/tag/v1.2.1) — 2026-12-22

### Added
- **Allowed Quote Pairs Selector (`SOL + USDC Pairs` Default):** Added a 3-option quote-pair filter in **⚙ Trading & Strategy** (`SOL + USDC Pairs` default, `SOL / wSOL Only`, `Any Quote Token`) with smart pool preference in the DEX Screener batch enricher—automatically blocking multi-hop wrapped BTC and exotic quote pairs (`WBTC`, `cbBTC`, `NVDAx`) before spending RugCheck or Gemini AI calls.
- **Cosmic Startup Brand Logo & Automatic GitHub Update Checker:** Added an animated vector recreation of the SolHorizon icon, shimmering two-tone wordmark (`LOCAL SOLANA DEX TRADING BOT • AI & RUG SHIELD`), sonar-pulsing version pill, background GitHub Releases API check with 3-second anti-spam click cooldown, and 1-click download redirect to `solhorizon.github.io` whenever a newer release is published.
- **Live Holographic `📜 What's New` Release History Viewer:** Added a clickable `📜 What's New` pill on the opening horizon and inside the Holo-HUD menu that dynamically fetches, caches, and renders all releases directly from GitHub `CHANGELOG.md` with clickable `vX.Y.Z • YYYY-MM-DD` navigation buttons and instant update cache pre-warming.

### Improved
- **Data-Driven Default Strategy & Screener Thresholds:** Upgraded default `Min Liquidity` (`$3,000` → `$8,000`), `Min 5m Volume` (`$800` → `$1,500`), and `Min 5m Buys` (`6` → `10`), and tightened default `Sell Slippage` (`12%` → `10%`) to prevent single-sell micro-pool stop-loss wicks and reduce exit slippage.
- **Expanded Beginner-Friendly Built-In Guide (`📖 Guide & Docs`):** Added plain-English explanations for Allowed Quote Pairs, all Pre-Buy Screener filter thresholds, the `🔍 OPTIC` Magnifier Lens, Table 1 row colors and status badges, and expanded Chapter 6's Solana & DEX Glossary.

---

## [v1.2.0](https://github.com/SolHorizon/SolHorizon/releases/tag/v1.2.0) — 2026-12-20

### Added
- **12-Second 0-CU Multi-Feed Discovery & 4-DEX Radar Rotation:** Replaced the 60-second on-chain RPC signature polling loop with a 12-second discovery cycle across DEX Screener live profiles, boosts, and rotating organic Solana pair searches (`SOLANA`, `PUMPSWAP`, `RAYDIUM`, and `METEORA`), slashing Alchemy Compute Unit usage by ~95% and adding a glowing, animated **`📡` Active Radar Badge** in Live Bot Telemetry.
- **Smart Second-Chance, Near-Miss AI Re-Check & Post-Win Cool-Off Engine:**
  - Tokens initially blocked only by early liquidity or momentum automatically receive configurable **2nd-chance re-checks** (default: up to `2` retries spaced `90s` apart, capped at 5 per scan) while hard rug risks and expired tokens stay permanently blocked.
  - Added configurable **multi-wave re-entry** (`Max Trades / Token` default `2` or `Unlimited`, `Re-Entry Cool-Off` default `5m` / min `2m`, `Allow re-entry after a loss` off by default) and optional **1-time follow-up AI re-grading** for `6–7/10` near-miss skips.
- **14 New Customizable Strategy, Slippage & Filter Controls (`⚙ Trading & Strategy`):** Exposed **Buy Slippage (%)**, **Sell Slippage (%)**, **Priority Fee (SOL)**, **Max Trades / Token** (+ `Unlimited`), **Re-Entry Cool-Off (m)**, **2nd-Chance Wait (s) & Max Retries**, **Allow Re-Entry After Loss**, **Near-Miss AI Re-Check**, **Min 5m Volume ($)**, **Min 5m Buys**, **Max 5m Gain (%)**, **Max FDV/Liq Ratio (x)**, **Min Holders**, and **Max Top 10%**—with dynamic Gemini AI prompt synchronization.
- **Unified Alien Holo-Glass Terminal (`HoloTheme.xaml`) & Sweeping Laser Scanline:** Restyled all four holographic modules (`API & Wallet`, `Trading & Strategy`, `Guide & Docs`, `Export CSV`) with translucent holo-glass cards, plasma-magenta high-risk frames, custom plasma pill toggle switches, reactor diamond radio selectors, glowing focus inputs, thin neon scrollbars, glowing corner brackets, and a continuous sweeping laser scanline.
- **Interactive Alien Optic Magnifier (`🔍 OPTIC`):** Added a toggleable `260×260` live optical reticle lens with a rotating cyber-ring, exact center click-dot alignment, and smooth mouse-wheel zoom (`1.30x`–`3.00x`) across the entire Holo-HUD.
- **Live Robot Cursor Gaze Tracking & Expanded 16-Sound Audio Suite:** The AI robot co-pilot's head and glowing cyan eyes now smoothly track your cursor across the window in Standby Mode and while projecting the Holo-HUD (with a gentle initial turn away from the hologram), paired with 8 new dedicated sci-fi sound effects (`Sounds\`) for switches, radio selectors, input focus, typing, active scrolling/scrollbar dragging, hyperlinks, and back/cancel actions.

### Improved
- **Execution & Exit Reliability Hardening:** Added `PairAddress` and highest-liquidity pool matching in the 2-second position exit tracker, RPC indexing retry plus SOL-value fallback for 9-decimal tokens on Live buys, and a Meteora DLMM WebSocket guard so discrete-bin pools use the 2-second HTTP price feed cleanly.
- **Built-In User Guide (`HoloDocsView`):** Updated all chapters to reflect the 12-second 0-CU radar, multi-wave re-entry rules, and customizable strategy parameters.

---

## [v1.1.1](https://github.com/SolHorizon/SolHorizon/releases/tag/v1.1.1) — 2026-12-18

### Added
- **Interactive AI Robot Co-Pilot (`MascotControl`):** Replaced the static right sidebar with an articulated robot mascot featuring periodic eye blinks, a live `PAPER` / `LIVE` chest monitor, zero-gravity thruster flight to the top when engines ignite, a visor scanner beam, and a double fist-pump + emerald `^ ^` eyes victory celebration on profitable exits.
- **Leftward Modal Holo-HUD & Unified Holographic Modules:** Clicking the robot's chest monitor projects a leftward holographic beam and modal HUD (`🔑 API & Wallet Settings`, `⚙ Trading & Strategy`, `📖 Guide & Docs`, `📊 Export Trade CSV`, and `🚀 IGNITE ENGINES`) that expands smoothly into full `740×580` holographic views while dimming only the left workspace—supporting `Esc` and chest-click dismissal.
- **Downward Live Bot Telemetry & Session Stats Holograms:** In Working Mode, the robot projects a downward holographic cone hosting the scrolling **Live Bot Telemetry** feed (with witty co-pilot status commentary) and the mode-aware **Session Stats** card (`Realized PnL`, `Closed Trades`, `Win Rate`, `Best Trade`, and `Avg Hold`).
- **Seamless Synthwave Ocean Backdrop & First-Ignition Workspace Reveal:** Added a full-window, dual-buffer crossfading synthwave ocean loop (`background.mp4`) at 100% brightness on startup—keeping Table 1 and Table 2 hidden until your first engine ignition, when they appear over a translucent `65%` dark-glass backdrop.
- **Custom Sci-Fi Audio Suite:** Added dedicated multi-channel sound effects for hologram open (`holo_open.mp3`), close (`holo_close.mp3`), hover (`holo_hover.mp3`), clicks (`holo_click.mp3`), engine ignition (`ignite.mp3`), standby (`standby.mp3`), and profitable exits (`profit.mp3`).

### Improved
- **Chest Stand-Down Safety Guard & Toolbar Styling:** Clicking the robot's chest monitor while positions are open prompts for confirmation (`Sell & Stand Down` vs. `Keep Working`) before standing down, and unified `STOP & SELL ALL` with the Table 2 dark-slate toolbar aesthetic.

---

## [v1.1.0](https://github.com/SolHorizon/SolHorizon/releases/tag/v1.1.0) — 2026-12-16

### Added
- **`Show Rejected (X)` Screener Toggle & `BLOCKED` Inspection Cards:** Added a live counter toggle in the Pre-Buy Screener header bar to inspect tokens filtered out by RugCheck, liquidity, age, or momentum rules—highlighted in dark crimson with exact `BLOCKED` rejection details on Line 2 and zero extra RPC, RugCheck, or Gemini AI calls.
- **Session Stats & Earnings Panel:** Added a dedicated mode-aware (`Paper` vs. `Live SOL`) session card in the bottom-right sidebar tracking **Realized PnL**, **Closed Trades**, **Win Rate (`W/L`)**, **Best Trade** (with smart symbol trimming & full tooltip), and **Avg Hold Time**, automatically synced with `Reset Paper Balance`.
- **Interactive Table Shortcuts & Live Refresh Preservation:**
  - Row selection (`TokenMintAddress`), active column sort arrows, and viewport scroll position (`ScrollIntoView`) now stay preserved across 60-second live scans, Gemini AI batches, and column sort inversions.
  - Added **Double-Click** on any row in Table 1 or Table 2 to open that token's live chart on DEX Screener, plus **`Esc` / empty-space click** to clear row selection.
- **Live SOL Pre-Start Balance Guard:** Added a pre-session balance check when clicking **Start Bot** in Live SOL Mode that blocks starting with an itemized shortfall breakdown if the burner wallet has less than `LiveSolPerSlot + GasBufferSol` (preserving access to **Reclaim Rent** before spending AI/RPC quota).

### Improved
- **4-Tier Priority `Safety Status` & AI Score Ranking:** `Safety Status` now displays clean badges (`SAFE`, `FILTERED (1..2)`, `WARN (1..N)`, `NO PAIR`) sorted automatically with `SAFE` tokens at the top (ranked by Gemini AI Score `10/10` → `1/10` → `Pending`), followed by `FILTERED`, `WARN`, and `NO PAIR`.
- **Refined Dark-Mode Palette & Responsive Toolbar Layout:** Updated selected rows to high-contrast slate-blue (`#233348`) with a cyan accent border (`#4FC3F7`), styled token ticker symbols in electric ice-cyan (`#7CE0FF`), updated negative PnL to fluorescent coral-red (`#FF5252`), and moved `Sell Selected`, `Reclaim Rent`, and `Export Trade CSV` into responsive header/navigation positions.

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
