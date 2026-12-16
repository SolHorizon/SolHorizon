# Security Policy

## Supported Versions

| Version | Supported |
| ------- | --------- |
| 1.1.0   | ✅ Yes (Latest) |
| 1.0.2   | ❌ Deprecated (Superseded by v1.1.0) |
| 1.0.1   | ❌ Deprecated (Superseded by v1.1.0) |
| 1.0.0   | ❌ Deprecated (Superseded by v1.1.0) |

## Local Encryption & Architecture
- **Zero External Servers:** SolHorizon connects strictly from the user's PC to user-configured endpoints (Alchemy/Helius RPC, Google Gemini, RugCheck, DEX Screener, Jupiter).
- **Windows DPAPI:** API keys and burner private keys are encrypted locally per Windows user account under `%LocalAppData%\SolHorizon\`.

## Binary Verification
Always verify the official installer SHA-256 checksum before running:
- **`SolHorizon-Setup.msi` (`v1.1.0`):** `89c57a7c7cd0f0402eeeb271a1b4621c4e1102be56b516e9defba4d99e7641b2`

## Reporting a Vulnerability
Please report any security concerns or bugs privately to **solhorizonapp@proton.me**.
