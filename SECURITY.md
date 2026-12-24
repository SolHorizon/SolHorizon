# Security Policy

## Supported Versions

| Version | Supported |
| ------- | --------- |
| 1.2.2   | ✅ Yes (Latest) |
| 1.2.1   | ❌ Deprecated (Superseded by v1.2.2) |
| 1.2.0   | ❌ Deprecated (Superseded by v1.2.2) |
| 1.1.1   | ❌ Deprecated (Superseded by v1.2.2) |
| 1.1.0   | ❌ Deprecated (Superseded by v1.2.2) |
| 1.0.2   | ❌ Deprecated (Superseded by v1.2.2) |
| 1.0.1   | ❌ Deprecated (Superseded by v1.2.2) |
| 1.0.0   | ❌ Deprecated (Superseded by v1.2.2) |

## Local Encryption & Architecture
- **Zero External Servers:** SolHorizon connects strictly from the user's PC to user-configured endpoints (Alchemy/Helius RPC, Google Gemini, RugCheck, DEX Screener, Jupiter) plus anonymous read-only update/changelog/partner checks against GitHub Releases.
- **Windows DPAPI:** API keys, burner private keys, and referral attribution settings are encrypted locally per Windows user account under `%LocalAppData%\SolHorizon\`.

## Binary Verification
Always verify the official installer SHA-256 checksum before running:
- **`SolHorizon-Setup.msi` (`v1.2.2`):** `a8f8d5209ff87d053b17f68ffd64849cd0f0e7597297e054d29cc84995b534cd`

## Reporting a Vulnerability
Please report any security concerns or bugs privately to **solhorizonapp@proton.me**.
