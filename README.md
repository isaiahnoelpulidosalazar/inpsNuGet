# inpsNuGet

`inpsNuGet` is a multipurpose .NET utility library: an embedded Python runtime manager, process/thread helpers, Windows Forms controls, sorting algorithms, text ciphers, conversions, validation helpers and geometry formulas.

---

## Installation

```bash
dotnet add package inpsNuGet
```

---

## Table of Contents
- [SimpleFileHandler](#simplefilehandler)

---

## SimpleFileHandler

```csharp
SimpleFileHandler.Write("o.txt", "x"); SimpleFileHandler.Append("o.txt", "y"); SimpleFileHandler.Read("o.txt");

// Throws IOException on Zip Slip entries
SimpleFileHandler.ExtractZipSafe("archive.zip", @"C:\Out");

var asm = Assembly.GetExecutingAssembly();
SimpleFileHandler.ProjectToLocation(asm, "config.json", @"C:\AppConfig");
SimpleFileHandler.ExtractEmbeddedZip(asm, "payload.zip", @"C:\AppPayload"); // no temp file
```