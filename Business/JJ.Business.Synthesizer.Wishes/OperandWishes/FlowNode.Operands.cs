#pragma warning disable IDE0130 // Namespace != folder
namespace JJ.Business.Synthesizer.Wishes;

// Operands in FlowNode

public partial class FlowNode
{
    /// <inheritdoc cref="_operand"/>
    public FlowNode A 
    { 
        get => _[_underlyingOutlet.A().NotNull()]; 
        set => _underlyingOutlet.SetA(value); 
    }
        
    /// <inheritdoc cref="_operand"/>
    public FlowNode B
    {
        get => _[_underlyingOutlet.B().NotNull()];
        set => _underlyingOutlet.SetB(value);
    }

    /// <inheritdoc cref="_operand"/>
    public FlowNode Frequency
    {
        get => _[_underlyingOutlet.Frequency().NotNull()];
        set => _underlyingOutlet.SetFrequency(value);
    }

    /// <inheritdoc cref="_operand"/>
    public bool SupportsFrequency => _underlyingOutlet.FrequencyIsSupported();

    /// <inheritdoc cref="_operand"/>
    public FlowNode Pitch
    {
        get => _[_underlyingOutlet.Pitch().NotNull()];
        set => _underlyingOutlet.SetPitch(value);
    }

    /// <inheritdoc cref="_operand"/>
    public bool SupportsPitch => _underlyingOutlet.PitchIsSupported();

    /// <inheritdoc cref="_operand"/>
    public FlowNode Signal
    {
        get => _[_underlyingOutlet.Signal().NotNull()];
        set => _underlyingOutlet.SetSignal(value);
    }

    /// <inheritdoc cref="_operand"/>
    public bool SupportsSignal => _underlyingOutlet.SignalIsSupported();

    /// <inheritdoc cref="_operand"/>
    public FlowNode Base
    {
        get => _[_underlyingOutlet.Base().NotNull()];
        set => _underlyingOutlet.SetBase(value);
    }

    /// <inheritdoc cref="_operand"/>
    public bool SupportsBase => _underlyingOutlet.BaseIsSupported();

    /// <inheritdoc cref="_operand"/>
    public FlowNode Exponent
    {
        get => _[_underlyingOutlet.Exponent().NotNull()];
        set => _underlyingOutlet.SetExponent(value);
    }

    /// <inheritdoc cref="_operand"/>
    public bool SupportsExponent => _underlyingOutlet.ExponentIsSupported();

    /// <inheritdoc cref="_operand"/>
    public FlowNode TimeDifference
    {
        get => _[_underlyingOutlet.TimeDifference().NotNull()];
        set => _underlyingOutlet.SetTimeDifference(value);
    }

    /// <inheritdoc cref="_operand"/>
    public bool SupportsTimeDifference => _underlyingOutlet.TimeDifferenceIsSupported();

    /// <inheritdoc cref="_operand"/>
    public FlowNode TimeScale
    {
        get => _[_underlyingOutlet.TimeScale().NotNull()];
        set => _underlyingOutlet.SetTimeScale(value);
    }

    /// <inheritdoc cref="_operand"/>
    public bool SupportsTimeScale => _underlyingOutlet.TimeScaleIsSupported();

    /// <inheritdoc cref="_operand"/>
    public FlowNode SpeedFactor
    {
        get => _[_underlyingOutlet.SpeedFactor().NotNull()];
        set => _underlyingOutlet.SetSpeedFactor(value);
    }

    /// <inheritdoc cref="_operand"/>
    public bool SupportsSpeedFactor => _underlyingOutlet.SpeedFactorIsSupported();
    
    // Origin (Obsolete)
        
    [Obsolete("Rarely used because default origin 0 usually works. " +
              "Otherwise consider use separate operators like Shift and Stretch instead.")]
    public FlowNode Origin => _[(_underlyingOutlet.Operator.NotNull().Inlets.ElementAtOrDefault(2)?.Input).NotNull()];
}