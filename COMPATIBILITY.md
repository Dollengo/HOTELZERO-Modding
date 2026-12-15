# API Compatibility and Migration Guidelines

HOTELZERO follows strict semantic versioning for its modding framework to ensure long-term stability and compatibility.

---

## 1. Engine & Runtime Requirements

- **Godot Engine**: 4.7+ (.NET / C# Edition) — [Download Godot Engine](https://godotengine.org/download)
- **Development SDK**: [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) or later.
- **Public API target**: `net8.0` for existing mod compatibility.
- **Language Level**: C# 12+

---

## 2. API Versioning Rules

The Modding API is tracked with its own version number (current version: `v1.0.0`):
- **Patch releases** (`v1.0.x`): Internal bug fixes, security enhancements, and performance optimizations. Zero breaking changes.
- **Minor releases** (`v1.x.0`): New hook interfaces, added extension points, additional asset loaders. Backward compatible.
- **Major releases** (`v2.0.0`): Breaking changes to interface signatures or manifest formats.

---

## 3. Specifying Compatibility in `mod.json`

Use the `min_api_version` and `max_api_version` fields to control supported engine versions:

```json
{
  "min_api_version": "v1.0.0",
  "max_api_version": "v1.99.99"
}
```

If the running game's Modding API version is outside the specified range, the mod will be safely disabled with an informative message in the log.
