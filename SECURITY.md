# Security Policy

## Supported Versions

| Version | Supported |
| ------- | --------- |
| 1.2.3   | ✅ Yes (Latest) |
| 1.2.2   | ❌ Deprecated (Superseded by v1.2.3) |
| 1.2.1   | ❌ Deprecated (Superseded by v1.2.3) |
| 1.2.0   | ❌ Deprecated (Superseded by v1.2.3) |
| 1.1.1   | ❌ Deprecated (Superseded by v1.2.3) |
| 1.1.0   | ❌ Deprecated (Superseded by v1.2.3) |
| 1.0.2   | ❌ Deprecated (Superseded by v1.2.3) |
| 1.0.1   | ❌ Deprecated (Superseded by v1.2.3) |
| 1.0.0   | ❌ Deprecated (Superseded by v1.2.3) |

## Open-Source Security Core & Local Encryption Architecture
- **Open-Source `SolHorizon.Core.dll`:** All Windows DPAPI encryption (`SecretsVault`), burner wallet key decoding & rent reclamation (`SolanaWalletManager`), non-custodial Jupiter swap routing/signing (`JupiterSwapClient`), and DEX Screener / RugCheck / pool vault verification (`MarketAndSafetyClient`) live in the unobfuscated `SolHorizon.Core/` project in this repository and are compiled transparently by GitHub Actions (`.github/workflows/build-core.yml`).
- **Runtime SHA-256 Tamper Lock:** `SolHorizon.exe` verifies the exact SHA-256 fingerprint of `SolHorizon.Core.dll` before starting any trading session—blocking modified or unofficial third-party DLLs.
- **Zero External Servers:** SolHorizon connects strictly from the user's PC to user-configured endpoints plus anonymous read-only update/changelog/partner checks against GitHub.
- **Windows DPAPI (`CurrentUser`):** API keys, burner private keys, strategy thresholds, and referral attribution settings are encrypted locally per Windows user account under `%LocalAppData%\SolHorizon\`.
- **Burner Wallet Isolation:** Always use a dedicated low-balance trading wallet funded only with the SOL you intend to trade, and back up your recovery phrase offline.

## Outbound Network Host Whitelist (Firewall Auditable)
Users running Windows Firewall, GlassWire, or packet monitors can verify that SolHorizon communicates **only** with these domains:

| Category | Exact Hostnames | Purpose |
| :--- | :--- | :--- |
| **Solana RPC & WebSockets** | `*.g.alchemy.com`, `*.helius-rpc.com`, `solana.com` | User-configured RPC balance, token accounts & live vault subscriptions |
| **DEX Discovery & Safety** | `dexscreener.com`, `api.rugcheck.xyz` | 0-CU pair discovery, 2s fallback pricing & pre-buy safety checks |
| **Swap Routing** | `quote-api.jup.ag`, `lite-api.jup.ag`, `api.jup.ag` | Non-custodial Jupiter swap quotes & transaction assembly |
| **AI Momentum Scoring** | `googleapis.com` | User-configured Google Gemini AI candidate grading |
| **Updates, Changelog & Partners** | `github.com`, `githubusercontent.com` | Anonymous read-only release version, `CHANGELOG.md` & `partners.json` checks |

## Software Bill of Materials (SBOM)
SolHorizon is compiled as a self-contained **.NET 10 (`net10.0-windows` / `win-x64`)** desktop application using only official Microsoft and standard open-source Solana NuGet packages:

| Dependency / Runtime | Purpose |
| :--- | :--- |
| **`SolHorizon.Core.dll` (Open Source)** | Unobfuscated security, DPAPI vault, wallet, Jupiter swap & RugCheck verification library |
| **Microsoft .NET 10 Desktop Runtime (`win-x64`)** | Core WPF UI framework, async networking (`HttpClient`), and JSON serialization (`System.Text.Json`) |
| **`System.Security.Cryptography.ProtectedData`** | Local Windows DPAPI (`CurrentUser`) encryption for API keys, private keys, and settings |
| **`Solnet.Wallet` / `Solnet.Rpc` / `Solnet.Programs`** | Local Ed25519 key derivation, Base58 encoding, transaction decoding, and local swap signing |
| **`Microsoft.Web.WebView2`** | Embedded hardware-accelerated WebView2 media rendering |

## Binary Verification & SLSA Attestation (`v1.2.3`)
Always verify both official SHA-256 checksums and GitHub Sigstore attestations before running:
- **`SolHorizon-Setup.msi` (`v1.2.3`):** `056e6d0166120febe29db09a6a484268d249a4f4902426173e3c3b3c56b6fa19`
- **`SolHorizon.Core.dll` ([GitHub Actions Build #8 & SLSA Attestations](https://github.com/SolHorizon/SolHorizon/actions/runs/51782570103)):** `E2E648D992445D2A787F1393CBCDE4F36FFF5A4C630A807C2C954F10169ECD01`

### Independent CLI Verification (SLSA Provenance & CycloneDX SBOM)
Any user with the [GitHub CLI (`gh`)](https://cli.github.com) installed can cryptographically verify that their installed `SolHorizon.Core.dll` was compiled directly on GitHub's cloud runners from this public repository:
```cmd
gh attestation verify "C:\Program Files\SolHorizon\SolHorizon\SolHorizon.Core.dll" --repo SolHorizon/SolHorizon

```

## Reporting a Vulnerability
Please report any security concerns or bugs privately to **solhorizonapp@proton.me**.
