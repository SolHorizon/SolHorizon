# 🚀 SolHorizon `v1.2.0` — Solana DEX Token Scanner & AI Rotational Bot

[![Platform](https://img.shields.io/badge/Platform-Windows%2010%2F11%20x64-0078D6?style=flat-square&logo=windows)](https://learn.microsoft.com/en-us/windows/release-health/windows11-release-information)
[![Framework](https://img.shields.io/badge/.NET-10.0%20Self--Contained-512BD4?style=flat-square&logo=dotnet)](https://learn.microsoft.com/en-us/dotnet/core/whats-new/dotnet-10/overview)
[![Release](https://img.shields.io/badge/Release-v1.2.0%20Public%20Beta-69F0AE?style=flat-square)](https://github.com/SolHorizon/SolHorizon/releases/latest)
[![VirusTotal](https://img.shields.io/badge/VirusTotal-Verified%20Scan-394EFF?style=flat-square&logo=virustotal)](https://www.virustotal.com/gui/file/d9bde4179cc3331e3f54204087278dbaed94fea89175b524a9971eca9b3bfb00)
[![Product Hunt](https://img.shields.io/badge/Product%20Hunt-Listed-FF6154?style=flat-square&logo=producthunt&logoColor=white)](https://producthunt.com/products/solhorizon?launch=solhorizon)

**SolHorizon** is a free, non-custodial Windows desktop trading terminal for Solana DEX tokens. It combines a 12-second 0-CU multi-DEX discovery engine, automated RugCheck & momentum safety filtering, Google Gemini AI scoring, and sub-second WebSocket position tracking—running **100% locally on your own PC**.


> 🧪 **v1.2.0 Public Beta — Early Testers Wanted!**  
> SolHorizon `v1.2.0` is now live with our **12-second 0-CU 4-DEX Radar**, **Unified Alien Holo-Glass Terminal**, **Interactive Optic Magnifier (`🔍 OPTIC`)**, **Cursor-Tracking AI Robot Co-Pilot**, and **14 new customizable strategy & slippage parameters**! Download the Windows installer from **[Releases](https://github.com/SolHorizon/SolHorizon/releases/latest)**, test your strategies risk-free in **Paper Mode**, and send bug reports, exported CSVs, or feature requests to **solhorizonapp@proton.me** or via **[GitHub Issues](https://github.com/SolHorizon/SolHorizon/issues)**.


<p align="center">
  <img src="solhorizon.jpg" alt="SolHorizon v1.2.0 AI Robot Co-Pilot & Leftward Holo-HUD">
</p>


---

## ✨ Key Features

- **🤖 Cursor-Tracking AI Robot Co-Pilot & Alien Holo-Glass Terminal:** The articulated robot co-pilot's head and glowing cyan eyes smoothly track your cursor across the window. Click his chest monitor to project a leftward holographic beam and unified alien holo-glass HUD (`🔑 API & Wallet Settings`, `⚙ Trading & Strategy`, `📖 Guide & Docs`, `📊 Export Trade CSV`, and `🚀 IGNITE ENGINES`) featuring a sweeping laser scanline, custom plasma toggles, reactor radio selectors, 16 sci-fi audio cues, and a toggleable **`🔍 OPTIC` Magnifier Lens** (`1.30x`–`3.00x` scroll-wheel zoom).
- **📡 12-Second 0-CU Multi-Feed Discovery & 4-DEX Radar Rotation:** Scans DEX Screener live profiles, boosts, and rotating organic Solana pair searches across **SOLANA, PUMPSWAP, RAYDIUM, and METEORA** every 12 seconds using zero Alchemy RPC Compute Units—with a pulsing **`📡` Active Radar Badge** in Live Bot Telemetry.
- **🛡️ Pre-Buy RugCheck Shield, 2nd-Chance Re-Checks & `Show Rejected (X)` Inspector:** Automatically blocks active Mint/Freeze authorities, LP Lock `< 90%`, concentrated Top 10 holders, inflated FDV/Liquidity ratios, and heavy 5m sell pressure. Early launches blocked only by initial liquidity or momentum automatically receive configurable **2nd-chance re-checks** (`90s` apart), and toggling **Show Rejected (X)** lets you inspect blocked tokens in dark crimson with zero extra API calls.
- **🧠 Google Gemini AI Scoring (`8–10/10`) & Near-Miss Re-Grading:** Batches clean `SAFE` candidates to Gemini AI synced to your active strategy thresholds, ranks `SAFE` setups from `10/10` down to `1/10` above `FILTERED` and `WARN` rows, optionally gives `6–7/10` near-miss skips one follow-up AI check after your cool-off timer, and supports 1-click `Mint` copying plus double-click DEX Screener chart launch.
- **⚡ Sub-Second WebSocket & Pair-Matched 2s Price Engine:** Subscribes directly to constant-product pool SOL/Token vaults via Helius/Alchemy WebSockets (backed by a pair-matched 2-second DEX Screener HTTP feed, also used as primary for Meteora DLMM pools) to execute exits in real time.
- **🎯 Customizable Rotational Risk, Slippage & Multi-Wave Re-Entry Controls:**
  - **14 Configurable Strategy Parameters:** Customize **Buy Slippage (%)**, **Sell Slippage (%)**, **Priority Fee (SOL)**, **Max Trades / Token** (+ `Unlimited`), **Re-Entry Cool-Off (m)**, **2nd-Chance Wait (s) & Max Retries**, **Allow Re-Entry After Loss**, **Near-Miss AI Re-Check**, **Min 5m Volume ($)**, **Min 5m Buys**, **Max 5m Gain (%)**, **Max FDV/Liq Ratio (x)**, **Min Holders**, and **Max Top 10%**.
  - **Trailing Take-Profit, Breakeven Lock, Stop-Loss & Stagnant Eviction:** Automated profit protection and slot rotation across both Paper Mode and Live SOL Mode.
  - **Automatic SPL / Token-2022 Rent Reclaim & Balance Guard:** Closes empty token accounts on every Live sell (plus a 1-click **Reclaim Rent** sweep) to recover `~0.00204 SOL` per trade, and verifies minimum `LiveSolPerSlot + GasBufferSol` before igniting engines in Live SOL Mode.
- **📈 Live Telemetry, Session Stats & Excel-Ready CSV Analytics:** Projects live co-pilot telemetry alongside mode-aware **Session Stats** (`Realized PnL`, `Closed Trades`, `Win Rate`, `Best Trade`, and `Avg Hold`) and safe mid-session CSV exports.

---

## 🔒 Security, Privacy & Transparency (No Server, No Key Collection)

Because SolHorizon is distributed as a compiled Windows binary to protect its proprietary execution engine, transparency and local security come first:

1. **Zero External Servers:** SolHorizon connects **only** directly from your PC to public APIs you configure (**Alchemy/Helius RPC, Google Gemini, RugCheck, DEX Screener, and Jupiter**).
2. **Windows DPAPI Local Encryption:** Your API keys, burner wallet private key, and strategy settings are encrypted locally on your machine (`%LocalAppData%\SolHorizon\`) tied strictly to your Windows user login.
3. **Burner Wallet Isolation:** Always use a dedicated, low-balance burner wallet funded only with the SOL you intend to trade.
4. **Honest, Transparent Fee Model:** SolHorizon is **100% free to download** with **no monthly subscriptions**. Live SOL sell swaps routed via Jupiter include a transparent **1.00% platform sell fee (`0.00%` on buys)** to fund ongoing development.
5. **Independent Malware Verification:** View the **[Official VirusTotal Scan Report](https://www.virustotal.com/gui/file/d9bde4179cc3331e3f54204087278dbaed94fea89175b524a9971eca9b3bfb00)** (100% clean — 0 detections across all 60 security vendors including Microsoft Defender, BitDefender, CrowdStrike & Malwarebytes) and verify the SHA-256 hash listed on the Release page.


---


## 📥 Download & Quick Start (Windows 10 / 11 64-Bit)

1. Go to the **[Releases Page](https://github.com/SolHorizon/SolHorizon/releases/latest)** and download **`SolHorizon-Setup.msi`**.
   - *Note on Windows SmartScreen:* Because `v1.2.0` is an indie release without a costly EV code-signing certificate yet, Windows Defender SmartScreen may display *"Windows protected your PC"*. Click **More info → Run anyway** (you can verify the installer's **SHA-256 checksum** on the Release page or check the **[VirusTotal Report](https://www.virustotal.com/gui/file/d9bde4179cc3331e3f54204087278dbaed94fea89175b524a9971eca9b3bfb00)** first).
2. Run **`SolHorizon-Setup.msi`** (all `.NET 10` dependencies are bundled—no extra runtimes needed; upgrades `v1.1.1` in place automatically).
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
