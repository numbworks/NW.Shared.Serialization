# NW.Shared.Serialization

`NW.Shared.Serialization` is a library that provides a facade over _System.Text.Json.JsonSerializer_ in order to simplify serialization and deserialization activities.

## Getting Started

If `/home/nw.shared.serialization` is the folder in which the `.nupkg` file is located, you can install it using this command:

```cmd
dotnet add package NW.Shared.Serialization --source /home/nw.shared.serialization
```

## This Library In Action

This example demonstrates how to use `ISerializer<T>` to serialize an object into JSON and deserialize it back into its original type:

```csharp
using System;
using NW.Shared.Serialization;

public record Settings(string Theme, string Language);
Settings settings = new("Dark", "English");

ISerializer<Settings> serializer = new Serializer<Settings>();
string serialized = serializer.Serialize(settings);
Console.WriteLine(serialized);

Settings deserialized = serializer.DeserializeOrDefault(serialized);
Console.WriteLine(deserialized);
```

By relying on an abstraction rather than a concrete implementation, serialization logic remains loosely coupled, reusable, and easy to replace or mock.

## License
MIT