# 🚀 SolHorizon `v1.0.2` — Solana DEX Token Scanner & AI Rotational Bot

[![Platform](https://img.shields.io/badge/Platform-Windows%2010%2F11%20x64-0078D6?style=flat-square&logo=windows)](https://learn.microsoft.com/en-us/windows/release-health/windows11-release-information)
[![Framework](https://img.shields.io/badge/.NET-10.0%20Self--Contained-512BD4?style=flat-square&logo=dotnet)](https://learn.microsoft.com/en-us/dotnet/core/whats-new/dotnet-10/overview)
[![Release](https://img.shields.io/badge/Release-v1.0.2%20Public%20Beta-69F0AE?style=flat-square)](https://github.com/SolHorizon/SolHorizon/releases/latest)
[![VirusTotal](https://img.shields.io/badge/VirusTotal-Verified%20Scan-394EFF?style=flat-square&logo=virustotal)](https://www.virustotal.com/gui/file/f4dba544492e52aa1263de9ec729004a0bd0618d124578417150ddf4e7fadf53)
[![Product Hunt](https://img.shields.io/badge/Product%20Hunt-Listed-FF6154?style=flat-square&logo=producthunt&logoColor=white)](https://producthunt.com/products/solhorizon?launch=solhorizon)

**SolHorizon** is a free, non-custodial Windows desktop trading terminal for Solana DEX tokens. It combines real-time multi-DEX pool discovery, automated RugCheck safety filtering, Google Gemini AI momentum scoring, and sub-second WebSocket position tracking—running **100% locally on your own PC**.


> 🧪 **v1.0.2 Public Beta — Early Testers Wanted!**  
> SolHorizon `v1.0.2` is now live! Download the Windows installer from **[Releases](https://github.com/SolHorizon/SolHorizon/releases/latest)**, test your strategies risk-free in **Paper Mode**, and send bug reports, exported CSVs, or feature requests to **solhorizonapp@proton.me** or via **[GitHub Issues](https://github.com/SolHorizon/SolHorizon/issues)**.



![SolHorizon v1.0.2 Paper Mode Dashboard](solhorizon.jpg)

---

## 🎬 Full Walkthrough Demo (Install → Paper Mode → Live SOL Proof)

https://github.com/user-attachments/assets/33a4eeb7-f047-455a-8df9-55d631bcf69b

---

## ✨ Key Features

- **🔍 5-DEX Automated Pool Discovery:** Scans DEX Screener live feeds plus on-chain transactions across **PumpSwap, Raydium, Raydium-CPMM, Meteora-DLMM, and Meteora-Pool** every 60 seconds.
- **🛡️ Pre-Buy RugCheck & Momentum Shield:** Automatically blocks tokens with active Mint/Freeze authorities, LP Lock `< 90%`, Top 10 holders `> 85%`, inflated FDV/Liquidity ratios (`> 18x`), low 5m buys, or heavy sell pressure before any AI call or swap occurs.
- **🤖 Google Gemini AI Scoring (`8–10/10` Filter):** Batches clean `SAFE` candidates to Gemini AI and highlights approved setups (`≥8/10`) in lime vs. skipped setups (`≤7/10`) in warm orange across a unified 2-tier screener card layout with 1-click `Mint` address copying.
- **⚡ Sub-Second WebSocket & 2s Price Engine:** Subscribes directly to pool SOL/Token vaults via Helius/Alchemy WebSockets (with 2-second DEX Screener HTTP backup) to execute exits in real time.
- **🎯 Automated Rotational Risk Management:**
  - **Trailing Take-Profit:** Arms at your TP% (default `+25%`) and trails peak profit (default `-8%` pullback) to ride breakouts.
  - **Breakeven Lock:** Arms at `+16%` and locks a `+5%` protective floor so winning trades don't turn red.
  - **Stop-Loss & Stagnant Eviction:** Caps downside at `-15%` and rotates out sideways positions after `10` minutes to keep capital moving.
  - **Automatic SPL / Token-2022 Rent Reclaim:** Closes empty token accounts on every Live sell (plus a 1-click **Reclaim Rent** sweep) to recover `~0.00204 SOL` per trade.
- **📊 Excel-Ready CSV Trade Analytics:** Export Current Session or All-Time trade logs safely mid-session with separate **Paper** and **Live SOL** win-rate and net PnL summaries.

---

## 🔒 Security, Privacy & Transparency (No Server, No Key Collection)

Because SolHorizon is distributed as a compiled Windows binary to protect its proprietary execution engine, transparency and local security come first:

1. **Zero External Servers:** SolHorizon connects **only** directly from your PC to public APIs you configure (**Alchemy/Helius RPC, Google Gemini, RugCheck, DEX Screener, and Jupiter**).
2. **Windows DPAPI Local Encryption:** Your API keys, burner wallet private key, and strategy settings are encrypted locally on your machine (`%LocalAppData%\SolHorizon\`) tied strictly to your Windows user login.
3. **Burner Wallet Isolation:** Always use a dedicated, low-balance burner wallet funded only with the SOL you intend to trade.
4. **Honest, Transparent Fee Model:** SolHorizon is **100% free to download** with **no monthly subscriptions**. Live SOL sell swaps routed via Jupiter include a transparent **1.00% platform sell fee (`0.00%` on buys)** to fund ongoing development.
5. **Independent Malware Verification:** View the **[Official VirusTotal Scan Report](https://www.virustotal.com/gui/file/f4dba544492e52aa1263de9ec729004a0bd0618d124578417150ddf4e7fadf53)** (100% clean — 0 detections across all security vendors including Microsoft Defender, BitDefender, CrowdStrike & Malwarebytes) and verify the SHA-256 hash listed on the Release page.

---


## 📥 Download & Quick Start (Windows 10 / 11 64-Bit)

1. Go to the **[Releases Page](https://github.com/SolHorizon/SolHorizon/releases/latest)** and download **`SolHorizon-Setup.msi`**.
   - *Note on Windows SmartScreen:* Because `v1.0.2` is an indie release without a costly EV code-signing certificate yet, Windows Defender SmartScreen may display *"Windows protected your PC"*. Click **More info → Run anyway** (you can verify the installer's **SHA-256 checksum** on the Release page or check the **[VirusTotal Report](https://www.virustotal.com/gui/file/f4dba544492e52aa1263de9ec729004a0bd0618d124578417150ddf4e7fadf53)** first).
2. Run **`SolHorizon-Setup.msi`** (all `.NET 10` dependencies are bundled—no extra runtimes needed; upgrades `v1.0.1` in place automatically).
3. Launch **SolHorizon** from your Desktop shortcut and open **🔑 API & Wallet Settings**:
   - Paste your free **Alchemy Solana Mainnet RPC URL** and **Google Gemini API Key** *(required)*. Leave **Burner Private Key** and **Helius WebSocket URL** blank if testing Paper Mode only.
4. Open **⚙ Trading & Strategy**, confirm **🧪 Paper Mode** is selected, and click **▶ Start Bot (60s)** to watch live discovery and simulated trades risk-free!


---


## 📬 Tester Feedback & Support

- **Official Email:** `solhorizonapp@proton.me`
- **Bug Reports & Feature Ideas:** Open an issue in the **[Issues Tab](https://github.com/SolHorizon/SolHorizon/issues)** with your Windows version and exported CSV summary.

---

## ⚠️ Disclaimer

*Cryptocurrency and decentralized token trading carry substantial risk of financial loss. SolHorizon is an automated analytical and execution tool provided "as is" without warranties of any kind and does not constitute financial or investment advice. Always test thoroughly in Paper Mode first and never trade funds you cannot afford to lose.*
