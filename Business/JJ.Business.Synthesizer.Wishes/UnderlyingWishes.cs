namespace JJ.Business.Synthesizer.Wishes;

/// <inheritdoc cref="_underlyingextensions"/>
public partial class FlowNode
{
    /// <inheritdoc cref="_underlyingextensions"/>
    public Operator UnderlyingOperator => _underlyingOutlet.Operator;

    /// <inheritdoc cref="_underlyingcurve" />"/>
    public Curve UnderlyingCurve() => _underlyingOutlet.UnderlyingCurve();

    /// <inheritdoc cref="_underlyingcurveornull" />"/>
    public Curve? UnderlyingCurveOrNull() => _underlyingOutlet.UnderlyingCurveOrNull();

    /// <inheritdoc cref="_underlyingcurve" />"/>
    public FlowNode UnderlyingCurve(Curve curve) { _underlyingOutlet.UnderlyingCurve(curve); return this; }

    /// <inheritdoc cref="_underlyingsample" />
    public Sample UnderlyingSample() => _underlyingOutlet.UnderlyingSample();

    /// <inheritdoc cref="_underlyingsampleornull" />
    public Sample? UnderlyingSampleOrNull() => _underlyingOutlet.UnderlyingSampleOrNull();
        
    /// <inheritdoc cref="_underlyingsample" />
    public FlowNode UnderlyingSample(Sample sample) { _underlyingOutlet.UnderlyingSample(sample); return this; }
}

/// <inheritdoc cref="_underlyingextensions"/>
public static class UnderlyingExtensionWishes
{
    /// <inheritdoc cref="_underlyingcurve" />"/>
    public static Curve UnderlyingCurve(this Outlet outlet) 
        => outlet.NotNull().Operator.UnderlyingCurve();
 
    /// <inheritdoc cref="_underlyingcurveornull" />"/>
    public static Curve? UnderlyingCurveOrNull(this Outlet? outlet) 
        => outlet?.Operator?.UnderlyingCurveOrNull();

    /// <inheritdoc cref="_underlyingcurve" />"/>
    public static Outlet UnderlyingCurve(this Outlet outlet, Curve curve)
    {
        outlet.NotNull().Operator.UnderlyingCurve(curve);
        return outlet;
    }

    /// <inheritdoc cref="_underlyingsample" />
    public static Sample UnderlyingSample(this Outlet outlet) 
        => outlet.NotNull().Operator.UnderlyingSample();

    /// <inheritdoc cref="_underlyingsampleornull" />
    public static Sample? UnderlyingSampleOrNull(this Outlet? outlet) 
        => outlet?.Operator?.UnderlyingSampleOrNull();

    public static Outlet UnderlyingSample(this Outlet outlet, Sample sample)
    {
        ThrowIfNull(outlet);
        UnderlyingSample(outlet.Operator, sample);
        return outlet;
    }

    /// <inheritdoc cref="_underlyingcurve" />
    public static Curve UnderlyingCurve(this Operator op) 
        => op.NotNull().AsCurveIn.NotNull().Curve;

    /// <inheritdoc cref="_underlyingcurveornull" />
    public static Curve? UnderlyingCurveOrNull(this Operator? op) 
        => op?.AsCurveIn?.Curve;

    /// <inheritdoc cref="_underlyingcurve" />
    public static Operator UnderlyingCurve(this Operator op, Curve curve)
    {
        op.NotNull().AsCurveIn.NotNull().Curve = curve;
        return op;
    }
        
    /// <inheritdoc cref="_underlyingsample" />
    public static Sample UnderlyingSample(this Operator op) 
        => op.NotNull().AsSampleOperator.NotNull().Sample;
    
    /// <inheritdoc cref="_underlyingsampleornull" />
    public static Sample? UnderlyingSampleOrNull(this Operator? op) 
        => op?.AsSampleOperator?.Sample;

    /// <inheritdoc cref="_underlyingsample" />
    public static Operator UnderlyingSample(this Operator op, Sample sample)
    {
        op.NotNull().AsSampleOperator.NotNull().Sample = sample;
        return op;
    }
}