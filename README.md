# Molvon

A plugin for Grasshopper 2 in Rhino 9. Targets .NET 8 and .NET Framework 4.8.

```sh
dotnet build Molvon.slnx
```

Create a Yak package with Rhino 9 installed:

```sh
dotnet build Molvon.slnx -c Release -p:BuildYakPackage=true
```

Package output: `Molvon/bin/Release/`.

[MIT License](LICENSE)
