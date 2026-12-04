# Security Policy

## Supported Versions

| Version | Supported |
| ------- | --------- |
| 1.0.x   | ✅ Yes     |

## Local Encryption & Architecture
- **Zero External Servers:** SolHorizon connects strictly from the user's PC to user-configured endpoints (Alchemy/Helius RPC, Google Gemini, RugCheck, DEX Screener, Jupiter).
- **Windows DPAPI:** API keys and burner private keys are encrypted locally per Windows user account under `%LocalAppData%\SolHorizon\`.

## Binary Verification
Always verify the official installer SHA-256 checksum before running:
- **`SolHorizon-Setup-v1.0.0.msi`:** `ca79ad395d25259108b798873744330291ff71c9ad76b4ca5be1784cbe81b165`

## Reporting a Vulnerability
Please report any security concerns or bugs privately to **solhorizonapp@proton.me**.
