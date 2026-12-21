using System.Collections;
using System.Diagnostics;
using System.Globalization;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.Intrinsics;
using Hypercube.Mathematics.Extensions;
using JetBrains.Annotations;

namespace Hypercube.Mathematics.Vectors;

/// <summary>
/// Represents a vector with two single-precision floating-point values.
/// </summary>
/// <remarks>
/// Uses SIMD optimization.
/// </remarks>
[DebuggerDisplay("{ToString()}")]
[PublicAPI, Serializable, StructLayout(LayoutKind.Sequential)]
public readonly struct Vector2 :
    IEquatable<Vector2>,
    IComparable<Vector2>,
    IComparable<float>,
    IEnumerable<float>,
    ISpanFormattable, 
    IAdditionOperators<Vector2, Vector2, Vector2>,
    ISubtractionOperators<Vector2, Vector2, Vector2>,
    IMultiplyOperators<Vector2, Vector2, Vector2>,
    IMultiplyOperators<Vector2, float, Vector2>,
    IDivisionOperators<Vector2, Vector2, Vector2>,
    IDivisionOperators<Vector2, float, Vector2>,
    IUnaryPlusOperators<Vector2, Vector2>,
    IUnaryNegationOperators<Vector2, Vector2>,
    IAdditiveIdentity<Vector2, Vector2>,
    IMultiplicativeIdentity<Vector2, Vector2>,
    IEqualityOperators<Vector2, Vector2, bool>,
    IMinMaxValue<Vector2>
{
    #region Constants
    
    /// <summary>
    /// The number of components in the vector.
    /// </summary>
    public const int Dimensionality = 2;
    
    public const int Range = Dimensionality - 1;
    
    /// <summary>
    /// A vector where all elements are <see cref="float.NaN"/>.
    /// <code>
    /// NaN, NaN
    /// </code>
    /// </summary>
    public static readonly Vector2 NaN = new(float.NaN);
    
    /// <summary>
    /// A vector where all elements are <see cref="float.PositiveInfinity"/>.
    /// <code>
    /// PositiveInfinity, PositiveInfinity
    /// </code>
    /// </summary>
    public static readonly Vector2 PositiveInfinity = new(float.PositiveInfinity);
    
    /// <summary>
    /// A vector where all elements are <see cref="float.NegativeInfinity"/>.
    /// <code>
    /// NegativeInfinity, NegativeInfinity
    /// </code>
    /// </summary>
    public static readonly Vector2 NegativeInfinity = new(float.NegativeInfinity);
    
    /// <summary>
    /// A vector where all elements are <see cref="float.MaxValue"/>.
    /// <code>
    /// MaxValue, MaxValue
    /// </code>
    /// </summary>
    public static readonly Vector2 MaxValue = new(float.MaxValue);
    
    /// <summary>
    /// A vector where all elements are <see cref="float.MinValue"/>.
    /// <code>
    /// MinValue, MinValue
    /// </code>
    /// </summary>
    public static readonly Vector2 MinValue = new(float.MinValue);
    
    /// <summary>
    /// A vector where all elements are zero.
    /// <code>
    /// 0, 0
    /// </code>
    /// </summary>
    public static readonly Vector2 Zero = new(0f);
    
    /// <summary>
    /// A vector where all elements are 1 / 2.
    /// <code>
    /// 0.5, 0.5
    /// </code>
    /// </summary>
    public static readonly Vector2 Half = new(0.5f);
    
    /// <summary>
    /// A vector where all elements are one.
    /// <code>
    /// 1, 1
    /// </code>
    /// </summary>
    public static readonly Vector2 One = new(1f);
    
    /// <summary>
    /// A vector where only X element is one.
    /// <code>
    /// 1, 0
    /// </code>
    /// </summary>
    public static readonly Vector2 UnitX = new(1f, 0f);
    
    /// <summary>
    /// A vector where only Y element is one.
    /// <code>
    /// 0, 1
    /// </code>
    /// </summary>
    public static readonly Vector2 UnitY = new(0f, 1f);
    
    public static Vector2 AdditiveIdentity
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => Zero;
    }

    public static Vector2 MultiplicativeIdentity
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => One;
    }

    static Vector2 IMinMaxValue<Vector2>.MinValue
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => MinValue;
    }

    static Vector2 IMinMaxValue<Vector2>.MaxValue
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => MaxValue;
    }
    
    #endregion

    #region Fields
    
    /// <summary>
    /// The X component of the vector.
    /// </summary>
    public readonly float X;

    /// <summary>
    /// The Y component of the vector.
    /// </summary>
    public readonly float Y;
    
    #endregion

    public Vector2 Absolute
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => Abs(this);
    }

    public Vector2 Rounded
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => Round(this);
    }

    public Vector2 Floored
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => Floor(this);
    }

    public Vector2 Ceiled
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => Ceiling(this);
    }

    public float AspectRatio
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => X / Y;
    }

    public float LengthSquared
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => Dot(this, this);
    }

    public float Length
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => float.Sqrt(LengthSquared);
    }
    
    public float LengthFast
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => 1f / float.ReciprocalSqrtEstimate(LengthSquared);
    }

    public Vector2 Normalized
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => this / Length;
    }
    
    public (float, Vector2) LengthNormalized
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get
        {
            var length = Length;
            return (length, this / length);
        }
    }
    
    public Vector2 NormalizedFast
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => this / LengthFast;
    }

    public float Summation
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => X + Y;
    }

    public float Production
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => X * Y;
    }

    public float Angle
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => float.Atan2(Y, X);
    }

    public float this[int index]
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => Get(index);
    }
    
    #region Constructors
    
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Vector2(float x, float y)
    {
        X = x;
        Y = y;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Vector2(double x, double y) : this((float) x, (float) y)
    {
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Vector2(float scalar) : this(scalar, scalar)
    {
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Vector2(double scalar) : this((float) scalar)
    {
    }
    
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Vector2(Vector2 vector) : this(vector.X, vector.Y)
    {
    }
    
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Vector2(Vector2d vector) : this(vector.X, vector.Y)
    {
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Vector2(Vector64<float> vector)
    {
        this = Unsafe.As<Vector64<float>, Vector2>(ref vector);
    }
    
    #endregion

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Deconstruct(out float x, out float y)
    {
        x = X;
        y = Y;
    }
    
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public float Get(int index)
    {
        Tools.ThrowIfOutOfRange(index, 0, Range);
        return Unsafe.Add(ref Unsafe.AsRef(in X), index);
    }
    
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Vector2 WithX(float value) => new(value, Y);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Vector2 WithY(float value) => new(X, value);

    #region Cast
    
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Angle AsAngle() => new(Angle);
    
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Vector2Angle AsVectorAngle() => new(X, Y);

    /// <summary>
    /// Returns a new array containing the vector elements.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public float[] AsArray() => [X, Y];
    
    /// <summary>
    /// Returns a new read-only span containing the vector elements.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public ReadOnlySpan<float> AsSpan() => AsUnsafeSpan();

    /// <summary>
    /// Returns a mutable <see cref="Span{float}"/> pointing directly to the vector memory.
    /// </summary>
    /// <remarks>
    /// <b>WARNING:</b> This bypasses the readonly constraint.
    /// <para>
    /// For safe, read-only access, use <see cref="AsSpan"/> instead.
    /// </para>
    /// </remarks>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Span<float> AsUnsafeSpan() => MemoryMarshal.CreateSpan(ref Unsafe.AsRef(in X), Dimensionality);
    
    /// <summary>
    /// Converts this vector to a SIMD Vector64 representation.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private Vector64<float> AsVector64() => Unsafe.As<Vector2, Vector64<float>>(ref Unsafe.AsRef(in this));
    
    #endregion

    #region Transformation

    /// <summary>
    /// Rotate vector CCW.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Vector2 Rotate(float angle)
        => Rotate(float.Cos(angle), float.Sin(angle));

    /// <summary>
    /// Rotate vector CCW.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Vector2 Rotate(Angle angle)
        => Rotate((float) angle.Cos, (float) angle.Sin);

    /// <summary>
    /// Rotate vector CCW.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Vector2 Rotate(Vector2Angle vector)
        => Rotate(vector.Cos, vector.Sin);
    
    /// <summary>
    /// Rotate vector CCW.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Vector2 Rotate(float cos, float sin) =>
        // [ cos; -sin ]
        // [ sin;  cos ]
        new(X * cos - Y * sin, X * sin + Y * cos);

    /// <summary>
    /// Rotate vector CW.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Vector2 InvRotate(float angle)
        => InvRotate(float.Cos(angle), float.Sin(angle));

    /// <summary>
    /// Rotate vector CW.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Vector2 InvRotate(Angle angle)
        => InvRotate((float) angle.Cos, (float) angle.Sin);

    /// <summary>
    /// Rotate vector CW.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Vector2 InvRotate(Vector2Angle vector)
        => InvRotate(vector.Cos, vector.Sin);
    
    /// <summary>
    /// Rotate vector CW.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Vector2 InvRotate(float cos, float sin) =>
        // [  cos; sin ]
        // [ -sin; cos ]
        new(X * cos + Y * sin, Y * cos - X * sin);

    #endregion
    
    #region Equality
        
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool Equals(Vector2 other) =>
        X.Equals(other.X) &&
        Y.Equals(other.Y);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool AboutEquals(Vector2 other, float tolerance = HyperMath.FloatTolerance) =>
        X.AboutEquals(other.X, tolerance) &&
        Y.AboutEquals(other.Y, tolerance);

    /// <inheritdoc />
    public override bool Equals(object? obj) =>
        obj is Vector2 other &&
        Equals(other);
    
    /// <inheritdoc />
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public override int GetHashCode() =>
        HashCode.Combine(X, Y);

    #endregion

    #region String Formating
    
    /// <inheritdoc />
    public override string ToString() =>
        ToString(null, CultureInfo.InvariantCulture);
    
    /// <inheritdoc />
    public string ToString(string? format, IFormatProvider? formatProvider) =>
        $"{X.ToString(format, formatProvider)}, {Y.ToString(format, formatProvider)}";
    
    /// <inheritdoc />
    public bool TryFormat(Span<char> destination, out int charsWritten, ReadOnlySpan<char> format,
        IFormatProvider? provider) => destination.TryWrite(provider, $"{X}, {Y}", out charsWritten);
    
    #endregion

    #region IEnumerable
    
    /// <inheritdoc />
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    public IEnumerator<float> GetEnumerator()
    {
        yield return X;
        yield return Y;
    }
    
    #endregion

    #region Comparation

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public int CompareTo(Vector2 other) => LengthSquared.CompareTo(other.LengthSquared);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public int CompareTo(float other) => LengthSquared.CompareTo(other * other);

    #endregion

    #region Math
    
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public float Dot(Vector2 b) => Dot(this, b);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public float DistanceSquared(Vector2 b) => DistanceSquared(this, b);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public float Distance(Vector2 b) => Distance(this, b);
   
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public float DistanceFast(Vector2 b) => DistanceFast(this, b);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Vector2 Reflect(Vector2 normale) => Reflect(this, normale);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Vector2 Lerp(Vector2 b, float t) => Lerp(this, b, t);
    
    #endregion
    
    #region Static Math

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector2 Abs(Vector2 vector) =>
        new(Vector64.Abs(vector.AsVector64()));

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector2 Round(Vector2 vector) =>
        new(Vector64.Round(vector.AsVector64()));

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector2 Floor(Vector2 vector) =>
        new(Vector64.Floor(vector.AsVector64()));

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector2 Ceiling(Vector2 vector) =>
        new(Vector64.Ceiling(vector.AsVector64()));

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector2 Min(Vector2 a, Vector2 b) =>
        new(Vector64.Min(a.AsVector64(), b.AsVector64()));
    
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector2 Min(params Vector2[] values)
    {
        ArgumentNullException.ThrowIfNull(values);

        if (values.Length == 0)
            throw new ArgumentException("Sequence contains no elements.", nameof(values));

        var result = values[0].AsVector64();
        for (var i = 1; i < values.Length; i++)
        {
            result = Vector64.Min(result, values[i].AsVector64());
        }

        return new Vector2(result);
    }
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector2 Min(in ReadOnlySpan<Vector2> values)
    {
        if (values.IsEmpty)
            throw new ArgumentException("Sequence contains no elements.", nameof(values));

        var result = values[0].AsVector64();
        for (var i = 1; i < values.Length; i++)
        {
            result = Vector64.Min(result, values[i].AsVector64());
        }

        return new Vector2(result);
    }
    
    /// <summary>
    /// Returns the component-wise maximum of two vectors without allocating an array.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector2 Max(Vector2 a, Vector2 b) =>
        new(Vector64.Max(a.AsVector64(), b.AsVector64()));

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector2 Max(params Vector2[] values)
    {
        ArgumentNullException.ThrowIfNull(values);

        if (values.Length == 0)
            throw new ArgumentException("Sequence contains no elements.", nameof(values));

        var result = values[0].AsVector64();
        for (var i = 1; i < values.Length; i++)
        {
            result = Vector64.Max(result, values[i].AsVector64());
        }

        return new Vector2(result);
    }
    
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector2 Max(in ReadOnlySpan<Vector2> values)
    {
        if (values.IsEmpty)
            throw new ArgumentException("Sequence contains no elements.", nameof(values));

        var result = values[0].AsVector64();
        for (var i = 1; i < values.Length; i++)
        {
            result = Vector64.Max(result, values[i].AsVector64());
        }

        return new Vector2(result);
    }
    
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector2 Clamp(Vector2 vector, Vector2 min, Vector2 max)
    {
        if (min.X > max.X || min.Y > max.Y)
            throw new ArgumentOutOfRangeException(nameof(min), "Clamp minimum cannot be greater than maximum.");
        return new Vector2(Vector64.Min(Vector64.Max(vector.AsVector64(), min.AsVector64()), max.AsVector64()));
    }
    
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static float Dot(Vector2 a, Vector2 b) =>
        Vector64.Dot(a.AsVector64(), b.AsVector64());

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static float DistanceSquared(Vector2 a, Vector2 b) =>
        (a - b).LengthSquared;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static float Distance(Vector2 a, Vector2 b) =>
        (a - b).Length;
   
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static float DistanceFast(Vector2 a, Vector2 b) =>
        (a - b).LengthFast;
    
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector2 Reflect(Vector2 v, Vector2 n) =>
        v - 2f * Dot(v, n) * n;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector2 Lerp(Vector2 a, Vector2 b, float t) =>
        new(Vector64.Lerp(a.AsVector64(), b.AsVector64(), Vector64.Create(t)));

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector2 CrossScalar(float s, Vector2 a) =>
        new(-s * a.Y, s * a.X);
    
    #endregion

    #region Operators

    #region Vector64

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector2 operator +(Vector2 a, Vector64<float> b) => new(a.AsVector64() + b);
    
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector2 operator +(Vector64<float> a, Vector2 b) => new(a + b.AsVector64());

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector2 operator -(Vector2 a, Vector64<float> b) => new(a.AsVector64() - b);

    public static Vector2 operator -(Vector64<float> a, Vector2 b) => new(a - b.AsVector64());
    
    #endregion

    #region Calculation
    
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator ==(Vector2 a, Vector2 b) => a.AboutEquals(b);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator !=(Vector2 a, Vector2 b) => !(a == b);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector2 operator +(Vector2 a, Vector2 b) => new(a.AsVector64() + b.AsVector64());
    
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector2 operator +(Vector2 a, float b) => a + Vector64.Create(b);
    
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector2 operator +(float a, Vector2 b) => b + a;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector2 operator +(Vector2 a) => a;
    
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector2 operator -(Vector2 a, Vector2 b) => new(a.AsVector64() - b.AsVector64());
    
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector2 operator -(Vector2 a, float b) => a - Vector64.Create(b);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector2 operator -(float a, Vector2 b) => b - a;
    
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector2 operator -(Vector2 a) => new(Vector64.Negate(a.AsVector64()));

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector2 operator *(Vector2 a, Vector2 b) => new(a.AsVector64() * b.AsVector64());
    
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector2 operator *(Vector2 a, float b) => new(a.AsVector64() * b);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector2 operator *(float a, Vector2 b) => b * a;
    
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector2 operator /(Vector2 a, Vector2 b) => new(a.AsVector64() / b.AsVector64());
    
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector2 operator /(Vector2 a, float b) => new(a.AsVector64() / b);
    
    #endregion

    #region Implict

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static implicit operator Vector2((float x, float y) a) => new(a.x, a.y);
    
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static implicit operator (float x, float y)(Vector2 a) => (a.X, a.Y);

    #endregion

    #region Explict

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static explicit operator Vector2i(Vector2 a) => new((int) a.X, (int) a.Y);
    
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static explicit operator Vector2d(Vector2 a) => new(a.X, a.Y);
    
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static explicit operator Vector2Angle(Vector2 a) => new(a.X, a.Y);
    
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static explicit operator Vector3(Vector2 a) => new(a);
    
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static explicit operator Vector3i(Vector2 a) => new((int) a.X, (int) a.Y, 0);
    
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static explicit operator Vector3d(Vector2 a) => new(a.X, a.Y, 0);
    
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static explicit operator Vector4(Vector2 a) => new(a);
    
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static explicit operator Vector5(Vector2 a) => new(a);

    #endregion
    
    #endregion
}
