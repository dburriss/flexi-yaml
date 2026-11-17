# How to read and change nested values by path

*How-to.* Uses the opt-in `YamlBuilders` API. Every edit returns a new `YamlValue`.

```fsharp
open Flexi.Yaml.YamlValueBuilders

let doc = YamlValue.Parse """
name: myapp
services:
  web:
    image: nginx
    ports: [80, 443]
"""
```

## Set, remove, read

```fsharp
let updated =
    doc
        .SetProperty("name", YamlValue.String "myapp2")
        .SetPath("services.web.image", YamlValue.String "nginx:1.27")
        .RemovePath("services.web.ports[0]")

updated.TryGetPath("services.web.image")   // Some (YamlValue.String "nginx:1.27")
updated.GetPath("services.web.image")      // raises if any step is missing
```

## Create missing parents

`SetPath` creates missing intermediate mappings and sequences, and pads a sequence with `Null` when
the index is past its end.

## Address a key containing `.`, `[` or `]`

Bracket-quote it:

```fsharp
doc.GetPath("""config["a.b"]""")
```

## Address a non-string key

The string DSL only covers string keys. Use the `YamlPath` builder:

```fsharp
let path = YamlPath.Root.Key("services").Key("web").Index(0)
doc.SetPath(path, YamlValue.String "nginx:1.27")
```

Full signatures and path syntax: [`YamlBuilders`](../reference.md#yamlbuilders). Runnable walkthrough:
[`examples/string-path-dsl.fsx`](../../examples/string-path-dsl.fsx).
