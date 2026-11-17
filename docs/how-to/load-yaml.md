# How to load YAML

*How-to.* Assumes you can already parse a string (see [Getting started](../tutorials/getting-started.md)).

## From a file, stream or URL

```fsharp
YamlValue.Load "config.yml"
YamlValue.Load "https://example.org/config.yml"
YamlValue.Load(File.OpenRead "config.yml")
```

## Asynchronously

```fsharp
async {
    let! config = YamlValue.AsyncLoad "https://example.org/config.yml"
    return config?version.AsString()
}
```

## Without throwing

Use `YamlValue.TryParse` to get an option instead of a `YamlParseException`.

## A multi-document stream

Split a `---`-separated stream with `ParseMultiple`:

```fsharp
let docs = YamlValue.ParseMultiple """
kind: Service
name: web
---
kind: Deployment
name: web
"""

docs |> Seq.map (fun d -> d?kind.AsString())   // seq ["Service"; "Deployment"]
```

Use `YamlDocument` instead if you also need directives or comments
([Preserve comments](preserve-comments.md)).

## Anchors, aliases and merge keys

They resolve while parsing; nothing to configure.

```fsharp
let compose = YamlValue.Parse """
defaults: &defaults
  restart: always
services:
  web:
    <<: *defaults
    image: nginx
"""

compose?services?web?restart.AsString()   // "always"
```

A recursive anchor raises `YamlParseException`.

The file, stream and URL loaders are not available under Fable; parse from a string there.
