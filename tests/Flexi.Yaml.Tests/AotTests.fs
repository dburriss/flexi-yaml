module Flexi.Yaml.Tests.AotTests

// .NET only (skipped by the Fable runner): these inspect the built assembly via reflection.

open System
open System.Reflection
open Xunit
open Flexi.Yaml
open Flexi.Yaml.YamlExtensions

[<Fact>]
let ``library has no __DebugDisplay methods (built --reflectionfree)`` () =
    let flags =
        BindingFlags.Public ||| BindingFlags.NonPublic ||| BindingFlags.Instance ||| BindingFlags.DeclaredOnly

    let offenders =
        typeof<YamlValue>.Assembly.GetTypes()
        |> Array.filter (fun t -> not (isNull (t.GetMethod("__DebugDisplay", flags))))
        |> Array.map (fun t -> t.FullName)

    // A __DebugDisplay body is `sprintf "%+A"`; Native AOT keeps it and drags FSharp.Core's
    // reflection-based printf into every app (IL2104/IL3053). See CHANGELOG 0.2.2.
    Assert.True(offenders.Length = 0, "types with __DebugDisplay: " + String.Join(", ", offenders))

[<Fact>]
let ``bare YamlValue.ToString is the compact structural print`` () =
    let v =
        YamlValue.Mapping [| YamlValue.String "name", YamlValue.String "web"; YamlValue.String "port", YamlValue.Number 8080M |]

    Assert.Equal("{\"name\": \"web\"; \"port\": 8080}", v.ToString())
    Assert.Equal("null", YamlValue.Null.ToString())

[<Fact>]
let ``failure messages describe the offending value without printf`` () =
    let ex = Assert.Throws<Exception>(fun () -> YamlValue.Number 1M |> fun v -> v.AsBoolean() |> ignore)
    Assert.Contains("not a boolean: 1", ex.Message)
