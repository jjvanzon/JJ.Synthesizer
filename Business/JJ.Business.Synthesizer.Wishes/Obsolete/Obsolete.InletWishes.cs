namespace JJ.Business.Synthesizer.Wishes.Obsolete;

using static InletUseDiscouragedMessages;

internal static class InletUseDiscouragedMessages
{
    public const string DiscouragedMessage =
        "Direct use of Inlets is rare and cumbersome. " +
        "Use Operators, Outlets, FlowNode and SynthWishes instead. " +
        "If direct Inlet access is needed for advanced use cases, this message can be ignored.";
}
    
// InletWishes CalculationWishes

[Obsolete(DiscouragedMessage)]
public static class InletCalculationExtensions
{
    [Obsolete(DiscouragedMessage)]
    public static double Calculate(this Inlet inlet, double time, ChannelEnum channelEnum)
    {
        if (!Has(channelEnum)) throw new Exception($"{nameof(channelEnum)} not defined.");
        return Calculate(inlet, time, channelEnum.Channel()!.Value);
    }
        
    [Obsolete(DiscouragedMessage)]
    public static double Calculate(this Inlet inlet, double time = 0, int channel = 0)
    {
        ThrowIfNull(inlet);
        var calculator = new OperatorCalculator(channel);
        return calculator.CalculateValue(inlet.Input, time);
    }
}

// InletWishes from IsWishes
    
[Obsolete(DiscouragedMessage)]
public static class InletIsExtensions
{
    [Obsolete(DiscouragedMessage)]
    public static bool IsCurve(this Inlet entity)
        => HasOperatorTypeName(entity, PropertyNames.CurveIn);

    [Obsolete(DiscouragedMessage)]
    public static bool IsSample(this Inlet entity)
        => HasOperatorTypeName(entity, nameof(PropertyNames.SampleOperator));

    /// <inheritdoc cref="_asconst" />
    [Obsolete(DiscouragedMessage)]
    public static double? AsConst(this Inlet inlet) => inlet.NotNull().Input?.AsConst();

    /// <inheritdoc cref="_asconst" />
    [Obsolete(DiscouragedMessage)]
    public static bool IsConst(this Inlet inlet) => inlet.NotNull().AsConst() != null;

    [Obsolete(DiscouragedMessage)]
    public static bool IsVar(this Inlet inlet) => inlet.NotNull().AsConst() == null;

    [Obsolete(DiscouragedMessage)]
    public static bool IsAdd(this Inlet entity) => HasOperatorTypeName(entity, Name().CutLeft("Is"));
        
    [Obsolete(DiscouragedMessage)]
    public static bool IsSubtract(this Inlet entity) => HasOperatorTypeName(entity, nameof(PropertyNames.Substract));
        
    [Obsolete(DiscouragedMessage)]
    public static bool IsMultiply(this Inlet entity) => HasOperatorTypeName(entity, Name().CutLeft("Is"));
        
    [Obsolete(DiscouragedMessage)]
    public static bool IsDivide(this Inlet entity) => HasOperatorTypeName(entity, Name().CutLeft("Is"));
        
    [Obsolete(DiscouragedMessage)]
    public static bool IsPower(this Inlet entity) => HasOperatorTypeName(entity, Name().CutLeft("Is"));
        
    [Obsolete(DiscouragedMessage)]
    public static bool IsSine(this Inlet entity) => HasOperatorTypeName(entity, Name().CutLeft("Is"));
        
    [Obsolete(DiscouragedMessage)]
    public static bool IsDelay(this Inlet entity) => HasOperatorTypeName(entity, nameof(PropertyNames.TimeAdd));
        
    [Obsolete(DiscouragedMessage)]
    public static bool IsSkip(this Inlet entity) => HasOperatorTypeName(entity, nameof(PropertyNames.TimeSubstract));
        
    [Obsolete(DiscouragedMessage)]
    public static bool IsStretch(this Inlet entity) => HasOperatorTypeName(entity, nameof(PropertyNames.TimeMultiply));
        
    [Obsolete(DiscouragedMessage)]
    public static bool IsSpeedUp(this Inlet entity) => HasOperatorTypeName(entity, nameof(PropertyNames.TimeDivide));
        
    [Obsolete(DiscouragedMessage)]
    public static bool IsTimePower(this Inlet entity) => HasOperatorTypeName(entity, Name().CutLeft("Is"));
        
    [Obsolete(DiscouragedMessage)]
    public static bool IsAdder(this Inlet entity) => HasOperatorTypeName(entity, Name().CutLeft("Is"));

    [Obsolete(DiscouragedMessage)]
    internal static bool HasOperatorTypeName(this Inlet inlet, string operatorTypeName)
    {
        return inlet.NotNull().Input?.HasOperatorTypeName(operatorTypeName) ?? false;
    }
}

// InletWishes from NameWishes
    
[Obsolete(DiscouragedMessage)]
public static class InletNameExtensions
{
    /// <inheritdoc cref="_names"/>
    [Obsolete(DiscouragedMessage)]
    public static Inlet SetName(this Inlet entity, string name)
    {
        ThrowIfNull(entity);
        entity.Input.SetName(name);
        return entity;
    }
}
    
// InletWishes from UnderlyingWishes

[Obsolete(DiscouragedMessage)]
public static class UnderlyingInletExtensions 
{
    /// <inheritdoc cref="_getcurve" />"/>
    [Obsolete(DiscouragedMessage)]
    public static Curve Curve(this Inlet entity) 
        => entity.NotNull().Input.NotNull().UnderlyingCurve();

    /// <inheritdoc cref="_getsample" />
    [Obsolete(DiscouragedMessage)]
    public static Sample Sample(this Inlet entity) 
        => entity.NotNull().Input.NotNull().UnderlyingSample();
}
    
// InletWishes from StringifyWishes

[Obsolete(DiscouragedMessage)]
public static class InletStringifyExtensions
{
    /// <inheritdoc cref="_stringify"/>
    [Obsolete(DiscouragedMessage)]
    public static string Stringify(this Inlet entity, bool singleLine = false, bool canOmitNameForBasicMath = false)
        => new Stringifier(singleLine, canOmitNameForBasicMath).StringifyRecursive(entity);

    [Obsolete(InletUseDiscouragedMessages.DiscouragedMessage)]
    internal static string StringifyRecursive(this Stringifier operatorStringifier, Inlet entity)
    {
        ThrowIfNull(operatorStringifier);
        operatorStringifier._sb = operatorStringifier.CreateStringBuilder();
        operatorStringifier.BuildStringRecursive(entity);
        return Stringifier.RemoveOuterBraces(operatorStringifier._sb.ToString());
    }
}

// Inlet Complexity

[Obsolete(DiscouragedMessage)]
public static class InletComplexityExtensions
{
    [Obsolete(DiscouragedMessage)]
    public static int Complexity(this Inlet inlet)
    {
        return inlet.NotNull().Input?.Complexity() ?? 0;
    }
}