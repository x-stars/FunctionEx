using System;
using System.Collections.Generic;

namespace XNetEx.Functions;

public static class CoreFunctions
{
    public static T Identity<T>(T value) => value;

    public static void Discard<T>(T value) { }

    public static T? Default<T>() => default;

    public static Func<T> Constant<T>(T value) => () => value;

    public static bool Not(bool value) => !value;

    public static bool IsNull<T>(T? instance) => instance is null;

    public static bool IsNotNull<T>(T? instance) => instance is not null;

    public static bool IsOfType<T>(object? instance) => instance is T;

    public static object? Box<T>(T value) => (object?)value;

    public static T? CastType<T>(object? instance) => (T?)instance;

    public static T? TryCastType<T>(object? instance) where T : class => instance as T;

    public static T? TryCastNullable<T>(object? instance) where T : struct => instance as T?;

    public static int Compare<T>(T? x, T? y) => Comparer<T?>.Default.Compare(x, y);

    public static bool Equals<T>(T? x, T? y) => EqualityComparer<T?>.Default.Equals(x, y);

    public static int GetHashCode<T>(T? obj) => EqualityComparer<T?>.Default.GetHashCode(obj!);

    public static Type? GetType<T>(object? instance) => instance?.GetType();

    public static string? ToString<T>(T? value) => value?.ToString();

    public static class NotNull
    {
        public static T Identity<T>(T? value) where T : notnull => value!;

        public static object Box<T>(T value) where T : notnull => (object)value;

        public static T CastType<T>(object instance) where T : notnull => (T)instance;

        public static Type GetType<T>(object instance) where T : notnull => instance.GetType();

        public static string? ToString<T>(T value) where T : notnull => value.ToString();
    }
}
