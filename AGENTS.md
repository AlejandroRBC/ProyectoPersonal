# AGENTS.md — IndividualMultimedia

Three independent project assignments (not a monorepo). No shared code, no tests, no CI, no linter.

## Projects

| Directory | Type | Notes |
|---|---|---|
| `Tarea_individual_1/` | C# .NET 10 WinForms | Texture classifier — run `dotnet build` inside `Tarea_individual_1/Tarea_individual_1/` |
| `Tarea_individual_2/` | C# .NET 10 WinForms | Smoothing filter — run `dotnet build` inside `Tarea_individual_2/Tarea_individual_2/Tarea_individual_2/` |
| `Tarea_individual_3/` | Unity WebGL (pre-built) | **Source not included** — only compiled output. Cannot rebuild. |

## Build

Both C# projects ship with pre-built binaries; rebuild if needed:

```
dotnet build Tarea_individual_1/Tarea_individual_1/Tarea_individual_1.csproj
dotnet build Tarea_individual_2/Tarea_individual_2/Tarea_individual_2/Tarea_individual_2/Tarea_individual_2.csproj
```

- Target framework `net10.0-windows` is **pre-release** — requires .NET 10 SDK (preview or recent nightly).
- `.slnx` files use the new XML solution format (VS 2022 17.12+). `dotnet build` on the `.slnx` also works.

## Conventions

- **Language**: All code, comments, and UI labels are in **Spanish**.
- No NuGet dependencies — pure `System.Drawing` + `System.Windows.Forms`.
- No `.gitignore` — `bin/`, `obj/`, and `.vs/` directories are currently tracked. Do not add them.
- No test projects, no code analysers, no formatter config.
