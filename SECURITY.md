# Security Policy

## Supported Versions

| Version | Supported |
| ------- | --------- |
| 1.0.1   | ✅ Yes (Latest) |
| 1.0.0   | ❌ Deprecated (Superseded by v1.0.1) |

## Local Encryption & Architecture
- **Zero External Servers:** SolHorizon connects strictly from the user's PC to user-configured endpoints (Alchemy/Helius RPC, Google Gemini, RugCheck, DEX Screener, Jupiter).
- **Windows DPAPI:** API keys and burner private keys are encrypted locally per Windows user account under `%LocalAppData%\SolHorizon\`.

## Binary Verification
Always verify the official installer SHA-256 checksum before running:
- **`SolHorizon-Setup.msi`:** `1cad22092fd6714643fd905eb6d02cc494e06d6cb4432ab98d833e936df824dd`

## Reporting a Vulnerability
Please report any security concerns or bugs privately to **solhorizonapp@proton.me**.
