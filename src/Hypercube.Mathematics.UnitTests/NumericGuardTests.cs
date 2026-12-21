using Hypercube.Mathematics.Vectors;

namespace Hypercube.Mathematics.UnitTests;

[TestFixture]
public sealed class NumericGuardTests
{
    [TestCase(double.Epsilon, true)]
    [TestCase(double.MaxValue, true)]
    [TestCase(double.PositiveInfinity, false)]
    [TestCase(double.NegativeInfinity, false)]
    [TestCase(double.NaN, false)]
    [TestCase(-0d, false)]
    public void PositiveFinitePreservesDoublePrecision(double duration, bool valid)
    {
        Assert.That(NumericGuard.IsPositiveFinite(duration), Is.EqualTo(valid));
        if (valid)
            Assert.DoesNotThrow(() => NumericGuard.ThrowIfNotPositiveFinite(duration));
        else
            Assert.That(Assert.Throws<ArgumentOutOfRangeException>(() => NumericGuard.ThrowIfNotPositiveFinite(duration))!.ParamName,
                Is.EqualTo(nameof(duration)));
    }

    [TestCase(-0f, true)]
    [TestCase(1f, true)]
    [TestCase(-float.Epsilon, false)]
    [TestCase(1.000001f, false)]
    [TestCase(float.NaN, false)]
    public void UnitIntervalIncludesItsEndpoints(float value, bool valid)
    {
        Assert.That(NumericGuard.IsInUnitInterval(value), Is.EqualTo(valid));
        if (valid)
            Assert.DoesNotThrow(() => NumericGuard.ThrowIfOutsideUnitInterval(value));
        else
            Assert.Throws<ArgumentOutOfRangeException>(() => NumericGuard.ThrowIfOutsideUnitInterval(value));
    }

    [Test]
    public void NonFiniteCoordinatesReportTheOwningArgument()
    {
        var point = new Vector3(0, 0, float.PositiveInfinity);
        Assert.That(NumericGuard.IsFinite(point), Is.False);
        var exception = Assert.Throws<ArgumentOutOfRangeException>(() => NumericGuard.ThrowIfNotFinite(point, "position"));
        Assert.That(exception!.ParamName, Is.EqualTo("position"));
    }
}
