# Security Policy

## Supported Versions

| Version | Supported |
| ------- | --------- |
| 1.0.2   | ✅ Yes (Latest) |
| 1.0.1   | ❌ Deprecated (Superseded by v1.0.2) |
| 1.0.0   | ❌ Deprecated (Superseded by v1.0.2) |

## Local Encryption & Architecture
- **Zero External Servers:** SolHorizon connects strictly from the user's PC to user-configured endpoints (Alchemy/Helius RPC, Google Gemini, RugCheck, DEX Screener, Jupiter).
- **Windows DPAPI:** API keys and burner private keys are encrypted locally per Windows user account under `%LocalAppData%\SolHorizon\`.

## Binary Verification
Always verify the official installer SHA-256 checksum before running:
- **`SolHorizon-Setup.msi` (`v1.0.2`):** `f4dba544492e52aa1263de9ec729004a0bd0618d124578417150ddf4e7fadf53`

## Reporting a Vulnerability
Please report any security concerns or bugs privately to **solhorizonapp@proton.me**.
