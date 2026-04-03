using System;

namespace XNetEx.Functions;

public static partial class FunctionConvert
{
    public static Action
        ToAction<TR>(
            this Func<TR> func)
    {
        return () =>
            func.Invoke();
    }

    public static Action<T1>
        ToAction<T1, TR>(
            this Func<T1, TR> func)
    {
        return (arg1) =>
            func.Invoke(arg1);
    }

    public static Action<T1, T2>
        ToAction<T1, T2, TR>(
            this Func<T1, T2, TR> func)
    {
        return (arg1, arg2) =>
            func.Invoke(arg1, arg2);
    }

    public static Action<T1, T2, T3>
        ToAction<T1, T2, T3, TR>(
            this Func<T1, T2, T3, TR> func)
    {
        return (arg1, arg2, arg3) =>
            func.Invoke(arg1, arg2, arg3);
    }

    public static Action<T1, T2, T3, T4>
        ToAction<T1, T2, T3, T4, TR>(
            this Func<T1, T2, T3, T4, TR> func)
    {
        return (arg1, arg2, arg3, arg4) =>
            func.Invoke(arg1, arg2, arg3, arg4);
    }

    public static Action<T1, T2, T3, T4, T5>
        ToAction<T1, T2, T3, T4, T5, TR>(
            this Func<T1, T2, T3, T4, T5, TR> func)
    {
        return (arg1, arg2, arg3, arg4, arg5) =>
            func.Invoke(arg1, arg2, arg3, arg4, arg5);
    }

    public static Action<T1, T2, T3, T4, T5, T6>
        ToAction<T1, T2, T3, T4, T5, T6, TR>(
            this Func<T1, T2, T3, T4, T5, T6, TR> func)
    {
        return (arg1, arg2, arg3, arg4, arg5, arg6) =>
            func.Invoke(arg1, arg2, arg3, arg4, arg5, arg6);
    }

    public static Action<T1, T2, T3, T4, T5, T6, T7>
        ToAction<T1, T2, T3, T4, T5, T6, T7, TR>(
            this Func<T1, T2, T3, T4, T5, T6, T7, TR> func)
    {
        return (arg1, arg2, arg3, arg4, arg5, arg6, arg7) =>
            func.Invoke(arg1, arg2, arg3, arg4, arg5, arg6, arg7);
    }

    public static Action<T1, T2, T3, T4, T5, T6, T7, T8>
        ToAction<T1, T2, T3, T4, T5, T6, T7, T8, TR>(
            this Func<T1, T2, T3, T4, T5, T6, T7, T8, TR> func)
    {
        return (arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8) =>
            func.Invoke(arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8);
    }

    public static Action<T1, T2, T3, T4, T5, T6, T7, T8, T9>
        ToAction<T1, T2, T3, T4, T5, T6, T7, T8, T9, TR>(
            this Func<T1, T2, T3, T4, T5, T6, T7, T8, T9, TR> func)
    {
        return (arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9) =>
            func.Invoke(arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9);
    }

    public static Action<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10>
        ToAction<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, TR>(
            this Func<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, TR> func)
    {
        return (arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, arg10) =>
            func.Invoke(arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, arg10);
    }

    public static Action<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11>
        ToAction<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, TR>(
            this Func<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, TR> func)
    {
        return (arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, arg10, arg11) =>
            func.Invoke(arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, arg10, arg11);
    }

    public static Action<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12>
        ToAction<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, TR>(
            this Func<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, TR> func)
    {
        return (arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, arg10, arg11, arg12) =>
            func.Invoke(arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, arg10, arg11, arg12);
    }

    public static Action<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13>
        ToAction<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, TR>(
            this Func<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, TR> func)
    {
        return (arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, arg10, arg11, arg12, arg13) =>
            func.Invoke(arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, arg10, arg11, arg12, arg13);
    }

    public static Action<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14>
        ToAction<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, TR>(
            this Func<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, TR> func)
    {
        return (arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, arg10, arg11, arg12, arg13, arg14) =>
            func.Invoke(arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, arg10, arg11, arg12, arg13, arg14);
    }

    public static Action<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15>
        ToAction<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, TR>(
            this Func<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, TR> func)
    {
        return (arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, arg10, arg11, arg12, arg13, arg14, arg15) =>
            func.Invoke(arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, arg10, arg11, arg12, arg13, arg14, arg15);
    }

    public static Action<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16>
        ToAction<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, TR>(
            this Func<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, TR> func)
    {
        return (arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, arg10, arg11, arg12, arg13, arg14, arg15, arg16) =>
            func.Invoke(arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, arg10, arg11, arg12, arg13, arg14, arg15, arg16);
    }
}
