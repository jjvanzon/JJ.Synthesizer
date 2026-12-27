namespace JJ.Business.Synthesizer.Wishes;

/// <inheritdoc cref="_underlyingextensions"/>
public partial class FlowNode
{
    /// <inheritdoc cref="_underlyingextensions"/>
    public Operator UnderlyingOperator => _underlyingOutlet.Operator;

    /// <inheritdoc cref="_underlyingcurve" />"/>
    public Curve UnderlyingCurve() => _underlyingOutlet.UnderlyingCurve();

    /// <inheritdoc cref="_underlyingcurve" />"/>
    public FlowNode UnderlyingCurve(Curve curve) { _underlyingOutlet.UnderlyingCurve(curve); return this; }

    /// <inheritdoc cref="_underlyingsample" />
    public Sample UnderlyingSample() => _underlyingOutlet.UnderlyingSample();
        
    /// <inheritdoc cref="_underlyingsample" />
    public FlowNode UnderlyingSample(Sample sample) { _underlyingOutlet.UnderlyingSample(sample); return this; }
}

/// <inheritdoc cref="_underlyingextensions"/>
public static class UnderlyingExtensionWishes
{
    /// <inheritdoc cref="_underlyingcurve" />"/>
    public static Curve UnderlyingCurve(this Outlet outlet)
    {
        ThrowIfNull(outlet);
        return UnderlyingCurve(outlet.Operator);
    }
        
    /// <inheritdoc cref="_underlyingcurve" />"/>
    public static Outlet UnderlyingCurve(this Outlet outlet, Curve curve)
    {
        ThrowIfNull(outlet);
        UnderlyingCurve(outlet.Operator, curve);
        return outlet;
    }

    /// <inheritdoc cref="_underlyingsample" />
    public static Sample UnderlyingSample(this Outlet outlet)
    {
        ThrowIfNull(outlet);
        return UnderlyingSample(outlet.Operator);
    }
        
    public static Outlet UnderlyingSample(this Outlet outlet, Sample sample)
    {
        ThrowIfNull(outlet);
        UnderlyingSample(outlet.Operator, sample);
        return outlet;
    }

    /// <inheritdoc cref="_underlyingcurve" />"/>
    public static Curve UnderlyingCurve(this Operator op) 
        => op.NotNull().AsCurveIn.NotNull().Curve;

    /// <inheritdoc cref="_underlyingcurve" />
    public static Operator UnderlyingCurve(this Operator op, Curve curve)
    {
        op.NotNull().AsCurveIn.NotNull().Curve = curve;
        return op;
    }
        
    /// <inheritdoc cref="_underlyingsample" />
    public static Sample UnderlyingSample(this Operator op) 
        => op.NotNull().AsSampleOperator.NotNull().Sample;

    /// <inheritdoc cref="_underlyingsample" />
    public static Operator UnderlyingSample(this Operator op, Sample sample)
    {
        op.NotNull().AsSampleOperator.NotNull().Sample = sample;
        return op;
    }
}