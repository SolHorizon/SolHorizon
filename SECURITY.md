# Security Policy

## Supported Versions

| Version | Supported |
| ------- | --------- |
| 1.2.0   | ✅ Yes (Latest) |
| 1.1.1   | ❌ Deprecated (Superseded by v1.2.0) |
| 1.1.0   | ❌ Deprecated (Superseded by v1.2.0) |
| 1.0.2   | ❌ Deprecated (Superseded by v1.2.0) |
| 1.0.1   | ❌ Deprecated (Superseded by v1.2.0) |
| 1.0.0   | ❌ Deprecated (Superseded by v1.2.0) |

## Local Encryption & Architecture
- **Zero External Servers:** SolHorizon connects strictly from the user's PC to user-configured endpoints (Alchemy/Helius RPC, Google Gemini, RugCheck, DEX Screener, Jupiter).
- **Windows DPAPI:** API keys and burner private keys are encrypted locally per Windows user account under `%LocalAppData%\SolHorizon\`.

## Binary Verification
Always verify the official installer SHA-256 checksum before running:
- **`SolHorizon-Setup.msi` (`v1.2.0`):** `d9bde4179cc3331e3f54204087278dbaed94fea89175b524a9971eca9b3bfb00`

## Reporting a Vulnerability
Please report any security concerns or bugs privately to **solhorizonapp@proton.me**.
