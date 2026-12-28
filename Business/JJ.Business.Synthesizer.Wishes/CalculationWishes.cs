namespace JJ.Business.Synthesizer.Wishes;

// Calculation

// SynthWishes

public partial class SynthWishes
{
    /// <inheritdoc cref="_synthwishescalculate"/>
    public double Calculate(Outlet outlet, double time) 
        => outlet.NotNull().Calculate(time, GetChannel ?? default);
}

public static class CalculationExtensionWishes
{
    // FlowNode
        
    public static double Calculate(this FlowNode flowNode) 
        => flowNode.NotNull().UnderlyingOutlet.Calculate();

    public static double Calculate(this FlowNode flowNode, double time) 
        => flowNode.NotNull().UnderlyingOutlet.Calculate(time);

    public static double Calculate(this FlowNode flowNode, double time, int channel) 
        => flowNode.NotNull().UnderlyingOutlet.Calculate(time, channel);

    // Curve

    public static double Calculate(this Curve curve, double time = 0)
        => new CurveCalculator(curve).CalculateValue(time);

    // Sample

    public static double Calculate(this Sample sample, double time = 0, int channel = 0)
        => SampleCalculatorFactory.CreateSampleCalculator(sample).CalculateValue(channel, time);

    // Operator

    public static double Calculate(this Outlet outlet, double time = 0, int channel = 0) 
        => new OperatorCalculator(channel).CalculateValue(outlet, time);

    public static double Calculate(this Operator op, double time = 0, int channel = 0)
    {
        ThrowIfNull(op);

        Outlet outlet;
        switch (op.Outlets.Count)
        { 
            case 1: 
                outlet = op.Outlets[0]; 
                break;

            default: 
                throw new Exception(
                    $"{nameof(Calculate)} can only be called on "+
                    $"{nameof(Operator)}s with exactly one {nameof(Outlet)}. " +
                    $"Consider calling {nameof(Operator)}.{nameof(Outlet)}.{nameof(Calculate)}() instead. " +
                    $"({nameof(op.OperatorTypeName)} = '{op.OperatorTypeName}')");
        }

        return Calculate(outlet, time, channel);
    }
}

// Complexity
    
public static class ComplexityExtensionWishes
{
    public static int Complexity(this Outlet outlet) 
        => Complexity(outlet.NotNull().Operator);

    public static int Complexity(this Operator op)
    {
        ThrowIfNull(op);

        var operators = new[] { op }.UnionRecursive(x => x.Operands()
            .Where(y => y != null)
            .Select(y => y!.Operator)
            .Where(z => z.IsVar()));
        return operators.Count();
    }
        
    public static int Complexity(this FlowNode flowNode) 
        => flowNode.NotNull().UnderlyingOutlet.Complexity();

    internal static int Complexity(this Tape tape) 
        => tape.NotNull().Outlets.Sum(Complexity);

    public static int Complexity(this Buff buff) 
        => Complexity(buff.NotNull().UnderlyingAudioFileOutput.NotNull());

    public static int Complexity(this AudioFileOutput entity) 
        => entity.NotNull().AudioFileOutputChannels.Sum(x => x.Complexity());

    public static int Complexity(this AudioFileOutputChannel entity) 
        => entity.NotNull().Outlet?.Complexity() ?? 0;
}

public partial class FlowNode
{
    public int Complexity => _underlyingOutlet.Complexity();
}