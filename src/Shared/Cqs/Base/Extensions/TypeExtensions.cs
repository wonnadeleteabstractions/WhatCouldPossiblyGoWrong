namespace WhatCouldPossiblyGoWrong.Shared.Cqs.Extensions;

/// <summary>
///     Extension for working with handler registration.
/// </summary>
internal static class TypeExtensions
{
    extension(Type type)
    {
        /// <summary>
        ///     Determines whether the specified type is an open generic type.
        /// </summary>
        public bool IsOpenGenericType()
            => type.IsGenericTypeDefinition || type.ContainsGenericParameters;

        /// <summary>
        ///     Determines whether the specified type is a concrete class (i.e., not abstract and not an interface).
        /// </summary>
        public bool IsConcreteType()
            => type is { IsAbstract: false, IsInterface: false };
    }
}