# Version 1.1.3
Automated GitHub builds for full transparency and cleaner code separation.

## New Features:
- **Automated GitHub Builds & Attestations:** Releases are now compiled and packaged directly on GitHub Actions from the public source code with build provenance attestations, making it easy to verify that the release binaries contain no malicious code.

## Key Improvements
- **Modular Code Architecture:** Separated the core uncensor logic from game-specific features into two distinct classes, making the uncensor engine reusable as a standalone library for other games in the future.