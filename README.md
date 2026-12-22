# 🚀 SolHorizon `v1.2.1` — Local Solana DEX Trading Bot & AI Scanner

[![Platform](https://img.shields.io/badge/Platform-Windows%2010%2F11%20x64-0078D6?style=flat-square&logo=windows)](https://learn.microsoft.com/en-us/windows/release-health/windows11-release-information)
[![Framework](https://img.shields.io/badge/.NET-10.0%20Self--Contained-512BD4?style=flat-square&logo=dotnet)](https://learn.microsoft.com/en-us/dotnet/core/whats-new/dotnet-10/overview)
[![Release](https://img.shields.io/badge/Release-v1.2.1%20Public%20Beta-69F0AE?style=flat-square)](https://github.com/SolHorizon/SolHorizon/releases/latest)
[![VirusTotal](https://img.shields.io/badge/VirusTotal-Verified%20Scan-394EFF?style=flat-square&logo=virustotal)](https://www.virustotal.com/gui/file/5087bbfb58593ab9035340d412339e98d8bbe784c81a695ebf9f046801722f27)
[![Product Hunt](https://img.shields.io/badge/Product%20Hunt-Listed-FF6154?style=flat-square&logo=producthunt&logoColor=white)](https://producthunt.com/products/solhorizon?launch=solhorizon)

**SolHorizon** is a free, non-custodial Windows desktop trading bot for Solana DEX tokens. It combines a 12-second 0-CU multi-DEX discovery radar, automated RugCheck & quote-pair safety filtering, Google Gemini AI momentum scoring, and sub-second WebSocket position tracking—running **100% locally on your own PC**.


> 🧪 **v1.2.1 Public Beta — What's New!**  
> SolHorizon `v1.2.1` adds the **Allowed Quote Pairs Selector (`SOL + USDC Pairs` default)** to block high-slippage wrapped BTC/exotic pools, a **Cosmic Startup Brand Logo with Automatic GitHub Update Detection**, an in-app **Holographic `📜 What's New` Release Viewer**, **data-driven default filter upgrades (`$8,000` Min Liquidity, `10%` Sell Slippage)**, and an **expanded beginner-friendly Knowledge Matrix**! Download the Windows installer from **[Releases](https://github.com/SolHorizon/SolHorizon/releases/latest)**, test risk-free in **Paper Mode**, and send feedback or exported CSVs to **solhorizonapp@proton.me** or via **[GitHub Issues](https://github.com/SolHorizon/SolHorizon/issues)**.


<p align="center">
  <img src="solhorizon.jpg" alt="SolHorizon v1.2.1 AI Robot Co-Pilot & Leftward Holo-HUD">
</p>


---

## ✨ Key Features

- **🌌 Cosmic Startup Brand Logo, Auto-Update Check & Live `📜 What's New` Viewer:** Features an animated vector recreation of the SolHorizon icon, shimmering wordmark, sonar-pulsing version pill with automatic background GitHub Releases detection (1-click redirect to `solhorizon.github.io`), and an in-app **Holographic `📜 What's New` Release History Viewer** synced directly with GitHub `CHANGELOG.md`.
- **🤖 Cursor-Tracking AI Robot Co-Pilot & Alien Holo-Glass Terminal:** The articulated robot co-pilot's head and glowing cyan eyes smoothly track your cursor across the window. Click his chest monitor to project a leftward holographic beam and unified alien holo-glass HUD (`🔑 API & Wallet Settings`, `⚙ Trading & Strategy`, `📖 Guide & Docs`, `📜 What's New`, `📊 Export Trade CSV`, and `🚀 IGNITE ENGINES`) featuring a sweeping laser scanline, custom plasma toggles, reactor radio selectors, 16 sci-fi audio cues, and a toggleable **`🔍 OPTIC` Magnifier Lens** (`1.30x`–`3.00x` scroll-wheel zoom).
- **📡 12-Second 0-CU Multi-Feed Discovery & 4-DEX Radar Rotation:** Scans DEX Screener live profiles, boosts, and rotating organic Solana pair searches across **SOLANA, PUMPSWAP, RAYDIUM, and METEORA** every 12 seconds using zero Alchemy RPC Compute Units—with a pulsing **`📡` Active Radar Badge** in Live Bot Telemetry.
- **🛡️ Pre-Buy RugCheck Shield, Allowed Quote Pairs Filter & `Show Rejected (X)` Inspector:** Automatically blocks active Mint/Freeze authorities, LP Lock `< 90%`, concentrated Top 10 holders, inflated FDV/Liquidity ratios, heavy 5m sell pressure, and disallowed quote pairs (**`SOL + USDC Pairs`** default blocks wrapped BTC `WBTC`/`cbBTC` and exotic multi-hop pools; also supports `SOL / wSOL Only` and `Any Quote Token`). Early launches blocked only by initial liquidity or momentum automatically receive configurable **2nd-chance re-checks** (`90s` apart), and toggling **Show Rejected (X)** lets you inspect blocked tokens in dark crimson with zero extra API calls.
- **🧠 Google Gemini AI Scoring (`8–10/10`) & Near-Miss Re-Grading:** Batches clean `SAFE` candidates to Gemini AI synced to your active strategy thresholds, ranks `SAFE` setups from `10/10` down to `1/10` above `FILTERED` and `WARN` rows, optionally gives `6–7/10` near-miss skips one follow-up AI check after your cool-off timer, and supports 1-click `Mint` copying plus double-click DEX Screener chart launch.
- **⚡ Sub-Second WebSocket & Pair-Matched 2s Price Engine:** Subscribes directly to constant-product pool SOL/Token vaults via Helius/Alchemy WebSockets (backed by a pair-matched 2-second DEX Screener HTTP feed, also used as primary for Meteora DLMM pools) to execute exits in real time.
- **🎯 Customizable Rotational Risk, Slippage & Multi-Wave Re-Entry Controls:**
  - **16 Configurable Strategy Parameters:** Customize **Allowed Quote Pairs**, **Buy Slippage (%)**, **Sell Slippage (%)**, **Priority Fee (SOL)**, **Max Trades / Token** (+ `Unlimited`), **Re-Entry Cool-Off (m)**, **2nd-Chance Wait (s) & Max Retries**, **Allow Re-Entry After Loss**, **Near-Miss AI Re-Check**, **Min Liquidity ($)**, **Min 5m Volume ($)**, **Min 5m Buys**, **Max 5m Gain (%)**, **Max FDV/Liq Ratio (x)**, **Min Holders**, and **Max Top 10%**.
  - **Trailing Take-Profit, Breakeven Lock, Stop-Loss & Stagnant Eviction:** Automated profit protection and slot rotation across both Paper Mode and Live SOL Mode.
  - **Automatic SPL / Token-2022 Rent Reclaim & Balance Guard:** Closes empty token accounts on every Live sell (plus a 1-click **Reclaim Rent** sweep) to recover `~0.00204 SOL` per trade, and verifies minimum `LiveSolPerSlot + GasBufferSol` before igniting engines in Live SOL Mode.
- **📈 Live Telemetry, Session Stats & Excel-Ready CSV Analytics:** Projects live co-pilot telemetry alongside mode-aware **Session Stats** (`Realized PnL`, `Closed Trades`, `Win Rate`, `Best Trade`, and `Avg Hold`) and safe mid-session CSV exports.

---

## 🔒 Security, Privacy & Transparency (No Server, No Key Collection)

Because SolHorizon is distributed as a compiled Windows binary to protect its proprietary execution engine, transparency and local security come first:

1. **Zero External Servers:** SolHorizon connects **only** directly from your PC to public APIs you configure (**Alchemy/Helius RPC, Google Gemini, RugCheck, DEX Screener, and Jupiter**) plus anonymous read-only update/changelog checks against GitHub Releases.
2. **Windows DPAPI Local Encryption:** Your API keys, burner wallet private key, and strategy settings are encrypted locally on your machine (`%LocalAppData%\SolHorizon\`) tied strictly to your Windows user login.
3. **Burner Wallet Isolation:** Always use a dedicated, low-balance burner wallet funded only with the SOL you intend to trade.
4. **Honest, Transparent Fee Model:** SolHorizon is **100% free to download** with **no monthly subscriptions**. Live SOL sell swaps routed via Jupiter include a transparent **1.00% platform sell fee (`0.00%` on buys)** to fund ongoing development.
5. **Independent Malware Verification:** View the **[Official VirusTotal Scan Report](https://virustotal.com/gui/file/5087bbfb58593ab9035340d412339e98d8bbe784c81a695ebf9f046801722f27)** (100% clean — **0 detections across all 58 security vendors** including Microsoft Defender, BitDefender, CrowdStrike, Kaspersky & Malwarebytes) and verify the SHA-256 hash listed on the Release page (`5087bbfb58593ab9035340d412339e98d8bbe784c81a695ebf9f046801722f27`).


---


## 📥 Download & Quick Start (Windows 10 / 11 64-Bit)

1. Go to the **[Releases Page](https://github.com/SolHorizon/SolHorizon/releases/latest)** and download **`SolHorizon-Setup.msi`**.
   - *Note on Windows SmartScreen:* Because `v1.2.1` is an indie release without a costly EV code-signing certificate yet, Windows Defender SmartScreen may display *"Windows protected your PC"*. Click **More info → Run anyway** (you can verify the installer's **SHA-256 checksum** `5087bbfb58593ab9035340d412339e98d8bbe784c81a695ebf9f046801722f27` on the Release page or check the **[VirusTotal Report](https://virustotal.com/gui/file/5087bbfb58593ab9035340d412339e98d8bbe784c81a695ebf9f046801722f27)** first).
2. Run **`SolHorizon-Setup.msi`** (all `.NET 10` dependencies are bundled—no extra runtimes needed; upgrades `v1.2.0` in place automatically).
3. Launch **SolHorizon** from your Desktop shortcut, click the robot's **chest monitor** to open the **SOLHORIZON HOLO-HUD**, and select **🔑 API & Wallet Settings**:
   - Paste your free **Alchemy Solana Mainnet RPC URL** and **Google Gemini API Key** *(required)*. Leave **Burner Private Key** and **Helius WebSocket URL** blank if testing Paper Mode only.
4. Open **⚙ Trading & Strategy**, confirm **🧪 Paper Mode** is selected (customize any thresholds or toggle **🔍 OPTIC** to zoom in), save, and click **🚀 IGNITE ENGINES** inside the Holo-HUD to reveal the screener and watch live 12-second discovery and simulated trades risk-free!


---



## 📬 Tester Feedback & Support

- **Official Email:** `solhorizonapp@proton.me`
- **Bug Reports & Feature Ideas:** Open an issue in the **[Issues Tab](https://github.com/SolHorizon/SolHorizon/issues)** with your Windows version and exported CSV summary.

---

## ⚠️ Disclaimer

*Cryptocurrency and decentralized token trading carry substantial risk of financial loss. SolHorizon is an automated analytical and execution tool provided "as is" without warranties of any kind and does not constitute financial or investment advice. Always test thoroughly in Paper Mode first and never trade funds you cannot afford to lose.*
