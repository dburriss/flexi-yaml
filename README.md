<p align="center">
  <img src="docs/images/flexi-yaml-logo.svg" alt="flexi.yaml" width="280">
</p>

<h3 align="center">An untyped, pipe-and-pattern-match YAML document API for F#.</h3>

<p align="center">
  Flexi.Yaml is YAML in the shape of <a href="https://fsprojects.github.io/FSharp.Data/library/JsonValue.html"><code>FSharp.Data</code>'s <code>JsonValue</code></a>:
  parse into a discriminated union, navigate with <code>?</code>, read with <code>AsInteger()</code>-style accessors, and write back out, comments included.
  Hand-written parser, zero dependencies, Fable compatible.
</p>

<p align="center">
  <a href="https://www.nuget.org/packages/Flexi.Yaml"><img src="https://img.shields.io/nuget/vpre/Flexi.Yaml?logo=nuget&label=Flexi.Yaml" alt="NuGet Flexi.Yaml"></a>
  <a href="https://www.nuget.org/packages/Flexi.Yaml"><img src="https://img.shields.io/nuget/dt/Flexi.Yaml?logo=nuget" alt="NuGet downloads"></a>
  <a href="https://github.com/dburriss/flexi-yaml/blob/main/LICENSE"><img src="https://img.shields.io/github/license/dburriss/flexi-yaml" alt="License"></a>
</p>

## What it does

- **Flow and block YAML.** Arbitrarily nested, including compact notation and explicit `? key` / `: value` pairs. See the [YAML mapping](docs/yaml-mapping.md).
- **Core-schema scalars plus `Timestamp`.** The Norway problem (`yes`/`no`/`on`/`off`) is deliberately left as strings. See [Design decisions](docs/explanation/design.md).
- **Block and multi-line scalars.** `|` and `>` with chomping and indent indicators.
- **Anchors, aliases and merge keys.** Resolved during parsing into a plain tree with shared subtrees. See [Load YAML](docs/how-to/load-yaml.md).
- **Multi-document streams.** `---`/`...` and `%YAML`/`%TAG` directives.
- **Comment round-tripping.** Through the separate `YamlDocument` type. See [Preserve comments](docs/how-to/preserve-comments.md).
- **Round-tripping emission.** Block or flow style, with `Parse(v.ToString(YamlSaveOptions.None)) = v`. See [Write YAML](docs/how-to/write-yaml.md).
- **Immutable editing.** `SetPath`/`GetPath`/`RemovePath` with a string-path DSL. See [Edit with paths](docs/how-to/edit-with-paths.md).
- **Source positions.** A span per node, plus the original text of timestamps and numbers. See [Track source positions](docs/how-to/track-source-positions.md).
- **Fable.** Compiles to JavaScript and Python from the same source. See [Fable support](docs/fable.md).

Looking for the JSON equivalent? See [flexi-json](https://github.com/dburriss/flexi-json).

## Get started

Add the [`Flexi.Yaml`](https://www.nuget.org/packages/Flexi.Yaml) package to an F# project (targets `netstandard2.0` and `net10.0`):

```bash
dotnet add package Flexi.Yaml
```

Then parse and read:

```fsharp
open Flexi.Yaml
open Flexi.Yaml.YamlExtensions

let info =
    YamlValue.Parse """
    name: Tomas          # given name
    born: 1985
    siblings:
      - Anna
      - Petr
    """

info?name.AsString()     // "Tomas"
info?born.AsInteger()    // 1985

for sibling in info?siblings do
    printfn "%s" (sibling.AsString())
```

The [getting started tutorial](docs/tutorials/getting-started.md) walks through parsing, editing and writing a document, and [`examples/`](examples/) has runnable scripts for every feature.

## Documentation

Organised by [Diataxis](https://diataxis.fr/), starting at the [docs index](docs/index.md):

| I want to... | Go to |
| --- | --- |
| Learn Flexi.Yaml by doing | [Getting started](docs/tutorials/getting-started.md) |
| Get a specific job done | [Load YAML](docs/how-to/load-yaml.md), [Write YAML](docs/how-to/write-yaml.md), [Edit with paths](docs/how-to/edit-with-paths.md), [Preserve comments](docs/how-to/preserve-comments.md), [Track source positions](docs/how-to/track-source-positions.md), [Fable](docs/fable.md) |
| Look up a type or member | [API reference](docs/reference.md), [YAML mapping](docs/yaml-mapping.md), [`JsonValue` parity](docs/jsonvalue-parity.md) |
| Understand why it works this way | [Design decisions](docs/explanation/design.md) |

More: [changelog](CHANGELOG.md) · [contributing](AGENTS.md) · [examples](examples/)

## License

[MIT](LICENSE)
