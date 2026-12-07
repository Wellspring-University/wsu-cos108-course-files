# Practical 12: Packaging and Release (starting point)

This folder is the complete FixIt solution as it should be at the **start** of this practical: everything from the
earlier practicals is finished, and the work for this one is marked `TODO`. If your own project is up to date, keep
working in it and copy across only the new files; otherwise copy this whole folder and continue from it.

```bash
dotnet test                                    # earlier practicals pass; this one's tests fail until you finish the TODOs
dotnet test --filter FullyQualifiedName~P12       # only this practical's tests
```

Compiler warnings such as CS0067 or CS8321 in a starter are expected: they point at code the TODOs will use.

| File | Line | TODO |
|---|---|---|
| `FixIt.Core/AppInfo.cs` | 16 | P12 Part A |
| `docs/CHANGELOG.md` | 12 | P12 Part C |
| `docs/CHANGELOG.md` | 9 | P12 Part C |
| `docs/INSTALL.md` | 13 | P12 Part C |
| `docs/INSTALL.md` | 5 | P12 Part C |
| `docs/INSTALL.md` | 9 | P12 Part C |
