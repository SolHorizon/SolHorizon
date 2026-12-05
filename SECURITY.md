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
- **`SolHorizon-Setup-v1.0.1.msi`:** `d00c0d233bbb6deaa281be38a9eb1592d195be50c06b670d0442a30c14304064`

## Reporting a Vulnerability
Please report any security concerns or bugs privately to **solhorizonapp@proton.me**.
