# How to write YAML

*How-to.*

## Build a value and emit it

```fsharp
let config =
    YamlValue.Mapping [|
        YamlValue.String "name",  YamlValue.String "web"
        YamlValue.String "port",  YamlValue.Number 8080M
        YamlValue.String "tags",  YamlValue.Sequence [| YamlValue.String "http"
                                                        YamlValue.String "public" |]
    |]

config.ToString(YamlSaveOptions.None)    // block style
config.ToString(YamlSaveOptions.Flow)    // {name: web, port: 8080, tags: [http, public]}
config.ToString(4)                       // block style, 4-space indent
```

Always pass an argument to `ToString`. A bare `x.ToString()` returns a compact debug print (for `YamlValue`), not
YAML.

## Write to a `TextWriter`

```fsharp
config.WriteTo(writer, YamlSaveOptions.None)
```

Not available under Fable.

## Add `---` / `...` markers

Pass `YamlSaveOptions.ExplicitDocumentMarkers`.

## Emit a float that stays a float

Nothing to do. `Float 1.0` is written `!!float 1.0` so it re-parses as a `Float`.

Options and their exact meaning: [`YamlSaveOptions`](../reference.md#yamlsaveoptions).
