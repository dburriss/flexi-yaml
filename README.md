# Flexi.Yaml

A YAML document API for F#, in the shape of [`FSharp.Data`'s `JsonValue`](https://fsprojects.github.io/FSharp.Data/library/JsonValue.html).

Parse YAML into a discriminated union you can pattern match, navigate with the `?` dynamic
operator, read with `AsInteger()`-style accessors, and write back out — including comments.

It gives you the *untyped* document: the thing you reach for when exploring a config file, munging
someone else's `docker-compose.yml`, or handling YAML you have never seen. The parser is hand-written
with zero dependencies.

Looking for the JSON equivalent? See [flexi-json](https://github.com/dburriss/flexi-json).

## Supported features

- **Flow and block YAML**, arbitrarily nested, including compact notation and explicit `? key` / `: value` pairs.
- **YAML core-schema scalars** plus `Timestamp`; the Norway problem (`yes`/`no`/`on`/`off`) is deliberately left as strings.
- **Block and multi-line scalars** (`|`, `>`, chomping and indent indicators).
- **Anchors, aliases and merge keys**, resolved during parsing into a plain tree with shared subtrees.
- **Multi-document streams** and `%YAML`/`%TAG` directives.
- **Comment round-tripping** through the separate `YamlDocument` type.
- **Round-tripping emission** in block or flow style: `Parse(v.ToString(YamlSaveOptions.None)) = v`.
- **Immutable editing** with `SetPath`/`GetPath`/`RemovePath` and a string-path DSL.
- **Source positions** per node, plus the original text of timestamps and numbers.
- **Fable**: compiles to JavaScript and Python from the same source.

## Install

```sh
dotnet add package Flexi.Yaml
```

## Quick start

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

## Documentation

Start at the [documentation index](docs/index.md).

| Need | Go to |
|---|---|
| A guided first walkthrough | [Getting started](docs/tutorials/getting-started.md) |
| To get a task done | [How-to guides](docs/index.md) |
| Exact API, mapping and `JsonValue` parity | [API reference](docs/reference.md), [YAML mapping](docs/yaml-mapping.md), [`JsonValue` parity](docs/jsonvalue-parity.md) |
| To know why it works this way | [Design decisions](docs/explanation/design.md) |
| JavaScript or Python | [Fable support](docs/fable.md) |
| Runnable scripts | [`examples/`](examples/) |

## License

MIT
