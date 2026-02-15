# Changelog

All notable changes to this project will be documented in this file.

## [1.1.7] - 2025-02-15

### Security
- **CRITICAL**: Removed hardcoded NuGet API key from project file
- Changed to use `NUGET_API_KEY` environment variable for NuGet push
- **IMPORTANT**: If you had access to this repository before this fix, please rotate your NuGet API key immediately

### Added
- Initial project setup
- GitHub repository created at https://github.com/tuzhongyi1983/Howell.Medium.Matroska

---

## How to Build and Publish

Before building in Release mode, set the NUGET_API_KEY environment variable:

```bash
# Windows (PowerShell)
$env:NUGET_API_KEY = "your-api-key-here"

# Windows (Command Prompt)
set NUGET_API_KEY=your-api-key-here

# Linux/macOS
export NUGET_API_KEY="your-api-key-here"
```
