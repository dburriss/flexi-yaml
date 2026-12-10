# Design decisions

*Explanation.* Why `Flexi.Yaml` behaves the way it does.

## Why an untyped document

`YamlDotNet` and `SharpYaml` are C# object-mapping libraries; `Legivel` and `YAMLicious` are typed
decoders in the Thoth style. All of them want the schema up front. `Flexi.Yaml` offers the untyped
document you reach for when exploring a config file, munging someone else's `docker-compose.yml`, or
writing a tool that must handle YAML it has never seen. That is what `JsonValue` does for JSON, so the
API copies its shape; see [`JsonValue` parity](../jsonvalue-parity.md).

## Why `Mapping` keys are `YamlValue`

YAML allows any node as a mapping key, so `Mapping` holds `(YamlValue * YamlValue)[]` rather than
`(string * YamlValue)[]`. The common case stays convenient: `?`, `GetProperty` and `Properties` work on
the string-keyed subset, and `Entries` exposes every pair.

## The Norway problem

Under YAML 1.1 the country code `NO` parsed silently as `false`. The core schema used here treats only
`true`/`false` (and capitalised forms) as booleans, so `yes`/`no`/`on`/`off` stay strings. To force a
string for anything else, quote it: quoted and block scalars are never resolved.

## Why comments live outside `YamlValue`

Adding a comment field to the union would make every pattern match carry it and break structural
equality. Instead `YamlDocument` pairs a clean `YamlValue` with a path-keyed table of comments, so
pattern matching stays simple and round-tripping with comments is opt-in.

## Why anchors are resolved at parse time

Anchors and aliases are expanded during parsing into a plain tree whose subtrees are shared, not
copied. An immutable tree cannot represent a cycle, so a recursive anchor is a parse error. A shared
graph can still expand exponentially when written out (the "billion laughs" shape), so the emitter
enforces an expansion budget.

## Why the emitter quotes so carefully

The guarantee is `Parse(v.ToString(YamlSaveOptions.None)) = v`. For that to hold, any string that would
read back as another type or structure must be quoted: `"true"`, `"123"`, `"null"`, `"2024-01-30"`, the
empty string, strings with leading or trailing whitespace, `: ` or ` #`, `<<` (a merge key) and `...`
(a document end). A `Float` that plain text cannot round-trip (`1.0`, `0.5`, `-0.0`) is written tagged,
`!!float 1.0`. An FsCheck property in `RoundTripTests` enforces this; a failure there is usually a
quoting bug before it is a parser bug.

## Why positions and number text are side tables

`Timestamp` holds a `DateTimeOffset` and `Number` a `decimal`, so `1.10` and `1.0` do not survive as
values. Changing the union would break matching code, so `ParseWithPositions` and `ParseWithMetadata`
return side tables keyed by JSON Pointer. Plain `Parse` is untouched and pays only a null check.

## Why a bare `ToString()` does not emit YAML

F# type extensions cannot override the virtual `ToString()` declared on the original type. For
`YamlValue` a no-argument call therefore resolves to an explicit `ToString()` override that returns the
compact debug print (`{"name": "web"; "port": 8080}`), the same text `[<StructuredFormatDisplay>]` shows in
F# Interactive and debugger views. Passing any argument (`x.ToString(YamlSaveOptions.None)` or
`x.ToString(2)`) reaches the real emitter. The same applies to `YamlDocument.ToString()`, except that
`YamlDocument` has no custom override: the library is compiled `--reflectionfree` (so Native AOT apps do not
pull in FSharp.Core's reflection-based printf), which means records and unions without an explicit
override no longer get a structural `ToString()`; a bare call returns the type name.

## Why the parser is hand-written

No dependencies keeps the package small and lets the same source compile with Fable to JavaScript and
Python. Correctness is checked three ways: a JSON corpus must parse to the same structure as
`JsonValue`, the round-trip property above, and curated yaml-test-suite conformance cases.
