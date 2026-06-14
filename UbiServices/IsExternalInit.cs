// Polyfill for System.Runtime.CompilerServices.IsExternalInit
// Required to use C# records and init-only setters on netstandard2.0
#if NETSTANDARD2_0
#pragma warning disable IDE0130 // Namespace does not match folder structure
// ReSharper disable once CheckNamespace
namespace System.Runtime.CompilerServices;

#pragma warning restore IDE0130 // Namespace does not match folder structure

internal static class IsExternalInit { }
#endif
