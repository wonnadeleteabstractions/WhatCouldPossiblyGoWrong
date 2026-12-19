namespace WhatCouldPossiblyGoWrong.Shared.Common.Domain;

/// <summary>
///     Marks a value object.
/// </summary>
public interface IValueObject;

/// <summary>
///     A value object that wraps a single value.
/// </summary>
public interface IValueObject<out TValue> : IValueObject
{
    TValue Value { get; }
}