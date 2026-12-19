# Security Policy

## Supported Versions

| Version | Supported |
| ------- | --------- |
| 1.1.1   | ✅ Yes (Latest) |
| 1.1.0   | ❌ Deprecated (Superseded by v1.1.1) |
| 1.0.2   | ❌ Deprecated (Superseded by v1.1.1) |
| 1.0.1   | ❌ Deprecated (Superseded by v1.1.1) |
| 1.0.0   | ❌ Deprecated (Superseded by v1.1.1) |

## Local Encryption & Architecture
- **Zero External Servers:** SolHorizon connects strictly from the user's PC to user-configured endpoints (Alchemy/Helius RPC, Google Gemini, RugCheck, DEX Screener, Jupiter).
- **Windows DPAPI:** API keys and burner private keys are encrypted locally per Windows user account under `%LocalAppData%\SolHorizon\`.

## Binary Verification
Always verify the official installer SHA-256 checksum before running:
- **`SolHorizon-Setup.msi` (`v1.1.1`):** `c6b61725f31e041dafbdf0d5729ad31ed91bf0542f130ab8d1c4b921d6ddf722`

## Reporting a Vulnerability
Please report any security concerns or bugs privately to **solhorizonapp@proton.me**.
