# How to preserve comments

*How-to.* `YamlValue.Parse` discards comments. Parse a `YamlDocument` instead.

```fsharp
let doc = YamlDocument.Parse """
# Service configuration
name: web     # the public name
port: 8080
"""

doc.Value?name.AsString()            // "web"
doc.ToString(YamlSaveOptions.None)   // comments are written back
```

`doc.Value` is the ordinary `YamlValue`. Comments, directives and trailing comments are held in a
table keyed by path from the root; see [Comment types](../reference.md#comment-types).

To drop comments on output, pass `YamlSaveOptions.SuppressComments`.

Why comments are not part of `YamlValue`: [Design decisions](../explanation/design.md#why-comments-live-outside-yamlvalue).
