namespace System.Runtime.CompilerServices;

/// <summary>
/// Polyfill required by the compiler for <c>init</c> accessors (records) when
/// targeting .NET Framework, where the type is not part of the BCL.
/// </summary>
public static class IsExternalInit
{
}
