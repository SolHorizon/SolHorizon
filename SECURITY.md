# Security Policy

## Supported Versions

| Version | Supported |
| ------- | --------- |
| 1.2.1   | ✅ Yes (Latest) |
| 1.2.0   | ❌ Deprecated (Superseded by v1.2.1) |
| 1.1.1   | ❌ Deprecated (Superseded by v1.2.1) |
| 1.1.0   | ❌ Deprecated (Superseded by v1.2.1) |
| 1.0.2   | ❌ Deprecated (Superseded by v1.2.1) |
| 1.0.1   | ❌ Deprecated (Superseded by v1.2.1) |
| 1.0.0   | ❌ Deprecated (Superseded by v1.2.1) |

## Local Encryption & Architecture
- **Zero External Servers:** SolHorizon connects strictly from the user's PC to user-configured endpoints (Alchemy/Helius RPC, Google Gemini, RugCheck, DEX Screener, Jupiter) plus anonymous read-only update/changelog checks against GitHub Releases.
- **Windows DPAPI:** API keys and burner private keys are encrypted locally per Windows user account under `%LocalAppData%\SolHorizon\`.

## Binary Verification
Always verify the official installer SHA-256 checksum before running:
- **`SolHorizon-Setup.msi` (`v1.2.1`):** `5087bbfb58593ab9035340d412339e98d8bbe784c81a695ebf9f046801722f27`

## Reporting a Vulnerability
Please report any security concerns or bugs privately to **solhorizonapp@proton.me**.
