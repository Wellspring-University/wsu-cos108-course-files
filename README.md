# WSU-COS 108: Application Design and Software Productivity Laboratory (course files)

Faculty of Computing, Wellspring University · Version 1.0 (December 2026)

These are the files you need for the WSU-COS 108 practicals. Use them with the Practical Manual. Across the
semester you build **FixIt**, a help-desk application for the University's maintenance requests, in **C#** with
.NET 10: a workflow, validated input, LINQ queries, CSV in and out, a safe JSON store, a feature for your
programme's track, tests and a release.

## Getting the files

Download them as a ZIP (green **Code** button, then **Download ZIP**) or, once you have Git installed:

```bash
git clone https://github.com/Wellspring-University/wsu-cos108-course-files cos108
```

## What is here

| Folder | Contents |
|---|---|
| `week1/` | Week 1 orientation: the `Hello` console project. |
| `p01/` to `p12/` | The FixIt solution as it should be at the **start** of each practical: everything from earlier practicals finished, and this practical's work marked `TODO`. Each folder has a README listing its TODOs. The data is in `data/`. |
| `appendix_d/` | Manual Appendix D: the first FixIt classes in C# (`CsFixIt`) and in Visual Basic (`VbFixIt`). Both print the same output. |

Start your own project from `p01/` in Week 2 and keep working in it. Each week, copy only the new files from the next
folder. If you fall behind, copy the whole next folder and carry on from there: no one is blocked by last week.

## Before Practical 1

You need the **.NET 10 SDK**, Git and VS Code with the C# Dev Kit. Follow the manual's Preliminary section, then:

```bash
cp -r p01 fixit && cd fixit                            # Windows: xcopy /E /I p01 fixit
dotnet --info                                          # shows SDK 10.0.x
dotnet test                                            # this practical's tests fail until you finish the TODOs
dotnet run --project FixIt.App -- --now "2027-03-01 09:00"
```

## Rules

- All data in these files is synthetic. Never edit the files in `data/` to make a test pass, and never change a test to make it pass.
- Never commit `bin/`, `obj/`, `TestResults/`, `publish/` or your own `fixit.json` (the `.gitignore` already excludes them).

## Copyright

Copyright © 2026 A. S. Olayinka. All rights reserved. Registered WSU-COS 108 students may use these files for their course work. See `NOTICE.txt`.
