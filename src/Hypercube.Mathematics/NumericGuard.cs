using System.Numerics;
using System.Runtime.CompilerServices;
using JetBrains.Annotations;
using Vector2i = Hypercube.Mathematics.Vectors.Vector2i;
using Vector2 = Hypercube.Mathematics.Vectors.Vector2;
using Vector3 = Hypercube.Mathematics.Vectors.Vector3;

namespace Hypercube.Mathematics;

/// <summary>
/// Checks numeric preconditions shared by simulation and rendering.
/// </summary>
[PublicAPI]
public static class NumericGuard
{
    /// <summary>
    /// Returns whether the value is finite and strictly greater than zero.
    /// </summary>
    public static bool IsPositiveFinite<T>(T value) where T : IFloatingPointIeee754<T> =>
        T.IsFinite(value) && value > T.Zero;

    /// <summary>
    /// Returns whether the value is finite and greater than or equal to zero.
    /// </summary>
    public static bool IsNonNegativeFinite<T>(T value) where T : IFloatingPointIeee754<T> =>
        T.IsFinite(value) && value >= T.Zero;

    /// <summary>
    /// Returns whether the value is in the closed interval from zero to one.
    /// </summary>
    public static bool IsInUnitInterval(float value) => value is >= 0 and <= 1;

    /// <summary>
    /// Returns whether the endpoints define a finite interval of positive length.
    /// </summary>
    public static bool IsFiniteOrderedRange(float min, float max) =>
        float.IsFinite(min) && float.IsFinite(max) && min < max;

    /// <summary>
    /// Requires a value in the closed interval from zero to one.
    /// </summary>
    public static void ThrowIfOutsideUnitInterval(float value, [CallerArgumentExpression(nameof(value))] string? paramName = null)
    {
        if (!IsInUnitInterval(value))
            throw new ArgumentOutOfRangeException(paramName, value, "Expected a number between zero and one.");
    }

    /// <summary>
    /// Returns whether each dimension is strictly greater than zero.
    /// </summary>
    public static bool IsPositiveSize(Vector2i size) => size is { X: > 0, Y: > 0 };

    /// <summary>
    /// Returns whether both coordinates are finite.
    /// </summary>
    public static bool IsFinite(Vector2 value) => float.IsFinite(value.X) && float.IsFinite(value.Y);

    /// <summary>
    /// Returns whether all three coordinates are finite.
    /// </summary>
    public static bool IsFinite(Vector3 value) =>
        float.IsFinite(value.X) && float.IsFinite(value.Y) && float.IsFinite(value.Z);

    /// <summary>
    /// Requires a finite scalar argument.
    /// </summary>
    public static void ThrowIfNotFinite<T>(T value, [CallerArgumentExpression(nameof(value))] string? paramName = null)
        where T : IFloatingPointIeee754<T>
    {
        if (!T.IsFinite(value))
            throw new ArgumentOutOfRangeException(paramName, value, "Expected a finite number.");
    }

    /// <summary>
    /// Requires two finite coordinates.
    /// </summary>
    public static void ThrowIfNotFinite(Vector2 value, [CallerArgumentExpression(nameof(value))] string? paramName = null)
    {
        if (!IsFinite(value))
            throw new ArgumentOutOfRangeException(paramName, value, "Expected finite coordinates.");
    }

    /// <summary>
    /// Requires three finite coordinates.
    /// </summary>
    public static void ThrowIfNotFinite(Vector3 value, [CallerArgumentExpression(nameof(value))] string? paramName = null)
    {
        if (!IsFinite(value))
            throw new ArgumentOutOfRangeException(paramName, value, "Expected finite coordinates.");
    }

    /// <summary>
    /// Requires a finite, strictly positive argument.
    /// </summary>
    public static void ThrowIfNotPositiveFinite<T>(T value, [CallerArgumentExpression(nameof(value))] string? paramName = null)
        where T : IFloatingPointIeee754<T>
    {
        if (!IsPositiveFinite(value))
            throw new ArgumentOutOfRangeException(paramName, value, "Expected a positive finite number.");
    }

    /// <summary>
    /// Requires a finite argument greater than or equal to zero.
    /// </summary>
    public static void ThrowIfNegativeOrNonFinite<T>(T value, [CallerArgumentExpression(nameof(value))] string? paramName = null)
        where T : IFloatingPointIeee754<T>
    {
        if (!IsNonNegativeFinite(value))
            throw new ArgumentOutOfRangeException(paramName, value, "Expected a non-negative finite number.");
    }
}
