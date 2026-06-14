// Polyfill for System.Runtime.CompilerServices.IsExternalInit
// Required to use C# records and init-only setters on netstandard2.0
#if NETSTANDARD2_0
namespace System.Runtime.CompilerServices;

internal static class IsExternalInit { }
#endif
