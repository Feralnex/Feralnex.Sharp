# About
Feralnex.Sharp is a collection of lightweight, reusable C# utilities designed to make everyday coding tasks cleaner, safer, and more expressive. This repository provides delegates, constants, extension methods, state abstractions, and helpers that can be easily integrated into any .NET project.

## Stack

- **Language:** C# 13 (.NET 10.0, SDK-style `.csproj`)
- **Key deps:** `CommunityToolkit.HighPerformance`, `Microsoft.Extensions.Hosting.Abstractions`, `Microsoft.Extensions.Options.ConfigurationExtensions`
- **Unsafe blocks enabled** (`AllowUnsafeBlocks`), nullable enabled, implicit usings disabled

## Features

- **Delegates for safe operations** (`TryHandler`, `RefHandler`)
- **Constants** for common values and platform specifics
- **Byte array / Span-of-bytes extensions** — insert/read primitives from `byte[]`, `Span<byte>`, `ReadOnlySpan<byte>`, with safe (`Insert`, `TryInsert`, `ToValue`, `TryToValue`), unsafe (`DangerousInsert`, `DangerousToValue`), and endianness variants
- **UnmanagedExtensions** — `Reverse()` for all unmanaged types, `ToBytes()` for endian-aware serialization
- **NumberExtensions** — SIMD-accelerated scanning (`DangerousIndexOfAnyNumberExcept`) via Vector128/256/512
- **Decimal extensions** — low-level decimal field access (`GetFlags`, `GetHi32`, `GetLo64`, `SetFlags`, `SetHi32`, `SetLo64`)
- **ArchitectureExtensions** — compile-time platform check via `Gate` (`IsProcess64Bit`)
- **StringExtensions** — zero-alloc `AsBytes()` for `ReadOnlySpan<byte>`
- **Gate** — binary state abstraction (Open / Closed) with `IfOpen`, `IfClosed`, `Match`, `TryMatch`
- **Pointer helpers** — unsafe pointer-based equivalents of ByteArrayExtensions for all primitive types
- **Library loader** — cross-platform native library loader (`Library.GetExport`) with caching
- **Lazy / ConcurrentLazy** — deferred initialization using Gate
- **Maybe / Option** — functional optional values with `Reference<T>` / `Value<T>`

## Delegates.cs

```csharp
public delegate bool TryHandler<TOutput>(out TOutput? output);
public delegate bool TryHandler<TInput, TOutput>(TInput source, out TOutput? output);
public delegate TOutput RefHandler<TInput, TOutput>(ref TInput input);
```

## Constants.cs

```csharp
public static class Constants
{
    public const int ByteSizeInBits = 8;
    public const string LibraryPrefix = "lib";
    public const string WindowsLibraryExtension = ".dll";
    public const string LinuxLibraryExtension = ".so";
}
```

## Byte array and Span-of-bytes extensions

Helpers for inserting and reading primitive values from `byte[]`, `Span<byte>`, and `ReadOnlySpan<byte>`.

```csharp
byte[] buffer = new byte[sizeof(short)];
short number = 12345;
buffer.Insert(0, number);                    // safe, throws on overflow
buffer.TryInsert(0, number);                 // safe, returns bool
buffer.DangerousInsert(0, number);           // no bounds check

Span<byte> span = new byte[sizeof(short)];
span.Insert(0, number, bigEndian: true);     // endian-aware insert
short value = span.ToValue<short>(0);        // read back
```

Supports all unmanaged types: bool, short, int, long, float, double, decimal, nint, nuint, and unsigned variants.

## UnmanagedExtensions

Endianness conversion and byte serialization for any unmanaged type.

```csharp
short value = 0x1234;
short reversed = value.Reverse();
byte[] bytes = value.ToBytes(bigEndian: true);
```

## NumberExtensions

SIMD-accelerated `DangerousIndexOfAnyNumberExcept` — locates the first element not matching a value, using Vector128/256/512 when available.

```csharp
int[] numbers = { 1, 1, 1, 2, 1 };
ref int start = ref numbers[0];
int index = start.DangerousIndexOfAnyNumberExcept(1, 0, numbers.Length);
// index == 3
```

## Gate

Binary state machine with functional query methods.

```csharp
Gate gate = Gate.Closed;
gate.IfClosed(() => Console.WriteLine("Closed"));
gate = Gate.Open;
gate.IfOpen(() => Console.WriteLine("Open"));
```

## Pointer helpers

Unsafe pointer equivalents of ByteArrayExtensions, for stackalloc / unmanaged scenarios.

```csharp
unsafe
{
    byte* buffer = stackalloc byte[10];
    Pointer.Insert(buffer, 10, 0, (short)12345);
    short value = Pointer.ToInt16(buffer, 10, 0);
}
```

## Library loader

Cross-platform native library loader with concurrent-dictionary caching.

```csharp
nint addPtr = Library.GetExport("mathlib", "add");
```

Automatically applies platform naming: `.dll` on Windows, `lib{name}.so` on Linux.

## Lazy / ConcurrentLazy

Gate-based deferred initialization.

```csharp
Lazy<int> deferred = new Lazy<int>(() => 99);
int value = deferred.Value; // initializes on first access
```

`ConcurrentLazy<T>` adds a thread-safety guard via an interlocked flag.

## Maybe / Option

Functional optional values.

```csharp
Reference<string> name = "Tomasz";
name.IfSome(n => Console.WriteLine($"Hello, {n}!"));
name.Clear();
name.IfNone(() => Console.WriteLine("No name set."));
```

- `Maybe<T>` — base abstraction (Some / None)
- `Option<T>` — mutable with validation support
- `Reference<T>` — for reference types
- `Value<T>` — for value types

## Layout

```
Feralnex.Sharp/                      → Library source (namespace-mirrored folders)
  Extensions/                 ByteArray, SpanOfBytes, Unmanaged, Number, Decimal, String, …
  Gate/State/                 Gate, OpenGate, ClosedGate
  Helpers/Pointer/            Unsafe pointer helpers per type
  Lazy/                       Lazy<T>, ConcurrentLazy<T>
  Maybe/                      Maybe<T>, Option<T>, Reference<T>, Value<T>
Feralnex.Sharp.Tests/                → xUnit tests mirroring source layout
```
