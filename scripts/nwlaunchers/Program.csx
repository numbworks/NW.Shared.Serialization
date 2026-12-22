using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Text.Json;

#region Shared Logic

string libraryName = ReadLibraryName();

LoadLibrary(libraryName);
Console.WriteLine($"Library '{libraryName}' loaded successfully.");

#endregion

#region Custom Logic

public record Settings(string Theme, string Language);
Settings settings = new("Dark", "English");

string entryPointName = "Serializer`1";
string serializerTypeName = $"{libraryName}.{entryPointName}, {libraryName}";

Type serializerType = Type.GetType(serializerTypeName)
    ?? throw new TypeLoadException($"Could not resolve '{serializerTypeName}' type.");
dynamic serializer = Activator.CreateInstance(serializerType.MakeGenericType(typeof(Settings)))
    ?? throw new InvalidOperationException("Could not instantiate serializer.");

string serialized = serializer.Serialize(settings);
Console.WriteLine(serialized);

Settings deserialized = serializer.DeserializeOrDefault(serialized);
Console.WriteLine(deserialized);

#endregion

#region Helpers

private string ReadLibraryName()
{

    if (Args.Count == 0 || string.IsNullOrWhiteSpace(Args[0]))
        throw new ArgumentException("Library name must be provided as the first argument from launch.json.");

    return Args[0];

}
private void LoadLibrary(string libraryName)
{

    string binPath = Environment.GetEnvironmentVariable("DOTNET_BIN_PATH")
        ?? throw new InvalidOperationException("DOTNET_BIN_PATH environment variable is not set.");

    string libraryDir = Path.Combine(binPath, libraryName, "bin", "net8.0");
    string mainDllPath = Path.Combine(libraryDir, $"{libraryName}.dll");

    if (!File.Exists(mainDllPath))
        throw new FileNotFoundException($"Assembly not found at: {mainDllPath}");

    AppDomain.CurrentDomain.AssemblyResolve += (sender, args) =>
    {
        string rawName = new AssemblyName(args.Name).Name;
        string assemblyFileName = rawName + ".dll";

        string localPath = Path.Combine(libraryDir, assemblyFileName);
        if (File.Exists(localPath))
            return Assembly.LoadFrom(localPath);

        string[] matches = Directory.GetFiles(binPath, assemblyFileName, SearchOption.AllDirectories);
        if (matches.Length > 0)
            return Assembly.LoadFrom(matches[0]);

        return null;
    };

    Assembly.LoadFrom(mainDllPath);

}
private dynamic CreateLibraryEntryPoint(string entrlyPointName, object[] entrlyPointParams, string libraryName)
{

    string typeName = $"{libraryName}.{entrlyPointName}, {libraryName}";

    Type counterType = Type.GetType(typeName)
        ?? throw new TypeLoadException($"Could not resolve '{typeName}' type.");

    return Activator.CreateInstance(counterType, entrlyPointParams);

}

#endregion