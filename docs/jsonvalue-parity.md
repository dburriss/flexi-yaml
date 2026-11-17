# `JsonValue` parity

*Reference.* `YamlValue` is shaped like
[`FSharp.Data.JsonValue`](https://fsprojects.github.io/FSharp.Data/library/JsonValue.html). This table
maps each `JsonValue` member to its `YamlValue` equivalent, plus the YAML-only additions.

| `JsonValue` | `YamlValue` | Note |
|---|---|---|
| `Parse(text)` | `Parse(text)` | Same name and shape. Comments are discarded; use `YamlDocument.Parse` to keep them. |
| `TryParse(text)` | `TryParse(text)` | Same name and shape. |
| — | `ParseMultiple(text)` | YAML-only: splits a `---`-separated multi-document stream. |
| `Load(stream \| reader \| uri)` | `Load(stream \| reader \| uri)` | Same name and shape. |
| `AsyncLoad(uri)` | `AsyncLoad(uri)` | Same name and shape. |
| `Request` / `RequestAsync` | — | Omitted; would require an HTTP dependency. |
| `String of string` | `String of string` | Same. |
| `Number of decimal` | `Number of decimal` | Same. |
| `Float of float` | `Float of float` | Same; also used for `.inf`/`-.inf`/`.nan`. |
| `Boolean of bool` | `Boolean of bool` | Same, but core-schema only — `yes`/`no`/`on`/`off` stay strings. |
| `Null` | `Null` | Same. |
| `Record of (string * JsonValue)[]` | `Mapping of (YamlValue * YamlValue)[]` | YAML permits non-string keys, so `Mapping` keys are `YamlValue`, not `string`. |
| `Array of JsonValue[]` | `Sequence of YamlValue[]` | YAML's term for the same shape. |
| — | `Timestamp of DateTimeOffset` | YAML-only: a native scalar type for ISO-8601 dates/date-times. |
| `( ? )` operator | `( ? )` operator | Same — `value?propertyName`, string-keyed only. |
| `AsBoolean`, `AsInteger`, `AsInteger64`, `AsDecimal`, `AsFloat`, `AsString`, `AsDateTime`, `AsGuid` | Same names | Identical signatures, including the `?cultureInfo` parameter. |
| `AsArray` | `AsArray` (alias `AsSequence`) | `AsSequence` is a YAML-flavoured alias for the same accessor. |
| `Properties` | `Properties` | String-keyed pairs only, same as `JsonValue`. |
| — | `Entries` | YAML-only: every mapping pair, including non-string keys. |
| `GetProperty`, `TryGetProperty` | Same names | Same signatures. |
| `InnerText` | `InnerText` | Same. |
| `ToString(?saveOptions)` | `ToString(saveOptions, ?indentationSpaces)` / `ToString(?indentationSpaces)` | Same idea; YAML adds an indentation parameter. See [Design decisions](explanation/design.md#why-a-bare-tostring-does-not-emit-yaml). |
| `WriteTo(writer, saveOptions)` | `WriteTo(writer, saveOptions, ?indentationSpaces)` | Same idea. |
| `JsonSaveOptions` | `YamlSaveOptions` | Adds `Flow` (JSON-style output) and `ExplicitDocumentMarkers` (`---`/`...`) to `JsonValue`'s formatting flags. |
| — | `YamlDocument` | YAML-only: pairs a `YamlValue` with comments, directives and multi-document support that `JsonValue` has no equivalent for. |
| — | Anchors / aliases (`&anchor`, `*alias`) | YAML-only: resolved during parsing into a shared (not copied) immutable tree. |
| — | Merge keys (`<<: *anchor`) | YAML-only: on by default. |

## Differences only

| `JsonValue` | `YamlValue` | Note |
|---|---|---|
| `Record of (string * JsonValue)[]` | `Mapping of (YamlValue * YamlValue)[]` | YAML permits non-string keys |
| `Array` | `Sequence` | YAML's term |
| — | `Timestamp of DateTimeOffset` | native YAML scalar type |
| `JsonSaveOptions` | `YamlSaveOptions` | block vs. flow style, comment suppression |
| `Request` / `RequestAsync` | — | omitted; would require an HTTP dependency |
| — | `YamlDocument` | comments, directives, multi-document streams, anchors/aliases, merge keys |

Everything else — `Parse`, `TryParse`, `ParseMultiple`, `Load`, `AsyncLoad`, `WriteTo`, the `?`
operator and the whole `As*` accessor family — matches `JsonValue` name for name.

Why the differences exist: [Design decisions](explanation/design.md).
