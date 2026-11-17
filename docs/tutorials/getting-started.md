# Getting started

*Tutorial.* In about ten minutes you will parse a YAML document, read values out of it, change one,
and write it back as YAML. Follow the steps in order.

You need the .NET SDK and an F# project (or `dotnet fsi`).

## 1. Install the package

```sh
dotnet add package Flexi.Yaml
```

## 2. Parse a document

```fsharp
open Flexi.Yaml
open Flexi.Yaml.YamlExtensions

let info =
    YamlValue.Parse """
    name: Tomas
    born: 1985
    siblings:
      - Anna
      - Petr
    """
```

`info` is a `YamlValue`, a discriminated union of the shapes a YAML node can have.

## 3. Read values

```fsharp
info?name.AsString()     // "Tomas"
info?born.AsInteger()    // 1985
```

`?` looks up a key; `AsString()` and `AsInteger()` convert the node to a .NET value.

## 4. Loop over a sequence

```fsharp
for sibling in info?siblings do
    printfn "%s" (sibling.AsString())
```

You should see `Anna` and `Petr` printed.

## 5. Change a value

`YamlValue` is immutable, so editing returns a new value.

```fsharp
open Flexi.Yaml.YamlValueBuilders

let updated = info.SetProperty("name", YamlValue.String "Tomas Petricek")
```

## 6. Write it back out

```fsharp
updated.ToString(YamlSaveOptions.None)
// name: Tomas Petricek
// born: 1985
// siblings:
//   - Anna
//   - Petr
```

Always pass an argument to `ToString`; a bare `ToString()` does not call the YAML emitter (see
[Design decisions](../explanation/design.md#why-a-bare-tostring-does-not-emit-yaml)).

## Where next

- Solve a specific task: the [how-to guides](../index.md).
- Look something up: the [API reference](../reference.md).
- Try more: [`examples/`](../../examples/).
