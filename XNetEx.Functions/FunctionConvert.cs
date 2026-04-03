using System;

namespace XNetEx.Functions;

public static partial class FunctionConvert
{
    public static Action<object?, EventArgs> ToAction(this EventHandler handler) => handler.Invoke;

    public static Action<object?, TArgs> ToAction<TArgs>(this EventHandler<TArgs> handler) => handler.Invoke;

    public static Func<T, T, int> ToFunc<T>(this Comparison<T> comparison) => comparison.Invoke;

    public static Func<TIn, TOut> ToFunc<TIn, TOut>(this Converter<TIn, TOut> converter) => converter.Invoke;

    public static Func<T, bool> ToFunc<T>(this Predicate<T> predicate) => predicate.Invoke;

    public static EventHandler ToEventHandler(this Action<object?, EventArgs> action) => action.Invoke;

    public static EventHandler<TArgs> ToEventHandler<TArgs>(this Action<object?, TArgs> action) => action.Invoke;

    public static Comparison<T> ToComparison<T>(this Func<T, T, int> func) => func.Invoke;

    public static Converter<TIn, TOut> ToConverter<TIn, TOut>(this Func<TIn, TOut> func) => func.Invoke;

    public static Predicate<T> ToPredicate<T>(this Func<T, bool> func) => func.Invoke;
}
