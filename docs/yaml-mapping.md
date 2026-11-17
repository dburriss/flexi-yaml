# YAML to `YamlValue` mapping

*Reference.* Plain scalars are resolved by the YAML core schema. Quoted and block scalars are always
`String`. Explicit tags (`!!str`, `!!int`, `!!bool`, …) override resolution.

| YAML | `YamlValue` |
|---|---|
| `null`, `Null`, `NULL`, `~`, empty | `Null` |
| `true`, `True`, `TRUE`, `false`, `False`, `FALSE` | `Boolean` |
| `123`, `-4`, `0o17`, `0xFF` | `Number` |
| `1.5`, `6.02e23` | `Number` if exactly representable as `decimal`, else `Float` |
| `.inf`, `-.inf`, `.nan` | `Float` |
| `2024-01-30`, `2024-01-30T09:15:00Z` | `Timestamp` |
| `'quoted'`, `"quoted"`, `|` and `>` blocks | `String` |
| anything else plain | `String` |
| `key: value` mappings, flow `{}` | `Mapping` |
| `- item` sequences, flow `[]` | `Sequence` |

`yes`, `no`, `on`, `off` are `String`, not `Boolean`.

Examples:

```fsharp
YamlValue.Parse "port: 8080"            // Mapping [| String "port", Number 8080M |]
YamlValue.Parse "port: '8080'"          // Mapping [| String "port", String "8080"  |]
YamlValue.Parse "country: no"           // String "no"
YamlValue.Parse "released: 2024-01-30"  // Timestamp 2024-01-30T00:00:00+00:00
YamlValue.Parse "1: one"                // Mapping [| Number 1M, String "one" |]
```
