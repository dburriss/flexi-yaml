# How to find where a node sits in the source

*How-to.* Use this for error messages, linters, or editor tooling.

## Get spans

```fsharp
let value, spans = YamlValue.ParseWithPositions "name: web\nports:\n  - 80\n"

spans.["/ports/0"]
// { Start = { Line = 3; Column = 5; Offset = 21 }
//   End   = { Line = 3; Column = 7; Offset = 23 } }
```

Keys are RFC 6901 JSON Pointers over the expanded tree (`""` is the root, `/a/0/b`, `~1` for `/`).
`Line` and `Column` are 1-based, `Offset` is a 0-based string index, `End` is exclusive.

## Get the original text of numbers and timestamps

```fsharp
let parsed = YamlValue.ParseWithMetadata "released: 2026-10-14\nversion: 1.10"
parsed.TimestampText.["/released"]   // "2026-10-14"
parsed.NumberText.["/version"]       // "1.10"
```

## Variants

`TryParseWithPositions`, `TryParseWithMetadata`, `ParseMultipleWithPositions` and
`ParseMultipleWithMetadata` are the non-throwing and multi-document forms. Details:
[Positions](../reference.md#positions).

A node reached through an alias, or merged in by `<<`, is positioned at the alias or `<<` site.
