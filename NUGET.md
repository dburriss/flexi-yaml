# Flexi.Yaml

A YAML document API for F#, in the shape of [`FSharp.Data`'s `JsonValue`](https://fsprojects.github.io/FSharp.Data/library/JsonValue.html).

Parse YAML into a discriminated union you can pattern match, navigate with the `?` dynamic
operator, read with `AsInteger()`-style accessors, and write back out — including comments.
Hand-written parser, zero dependencies, `netstandard2.0`/`net10.0`, AOT-compatible, and Fable-compatible
(JavaScript and Python).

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

## Editing with `SetPath`/`GetPath`

`YamlBuilders` adds an immutable edit API with a string-path DSL, beyond what `JsonValue` offers:

```fsharp
open Flexi.Yaml.YamlValueBuilders

let doc = YamlValue.Parse """
name: myapp
services:
  web:
    image: nginx
"""

let updated = doc.SetPath("services.web.image", YamlValue.String "nginx:1.27")
updated.TryGetPath("services.web.image")   // Some (YamlValue.String "nginx:1.27")
```

## Source positions and timestamp text

`ParseWithPositions` also returns the line/column/offset span of every node, keyed by JSON Pointer;
`ParseWithMetadata` additionally keeps the original text of timestamps and numbers. `Parse` is unchanged.

```fsharp
let value, spans = YamlValue.ParseWithPositions "name: web\nports:\n  - 80\n"
spans.["/ports/0"].Start.Line      // 3

let parsed = YamlValue.ParseWithMetadata "released: 2026-10-14\nversion: 1.10"
parsed.TimestampText.["/released"]  // "2026-10-14"
parsed.NumberText.["/version"]      // "1.10"
```

## Learn more

- Documentation index, tutorial and how-to guides: [`docs/index.md`](https://github.com/dburriss/flexi-yaml/blob/main/docs/index.md)
- API reference: [`docs/reference.md`](https://github.com/dburriss/flexi-yaml/blob/main/docs/reference.md)
- Fable (JS/Python) support and known differences: [`docs/fable.md`](https://github.com/dburriss/flexi-yaml/blob/main/docs/fable.md)
- Runnable example scripts: [`examples/`](https://github.com/dburriss/flexi-yaml/tree/main/examples)

## License

MIT
