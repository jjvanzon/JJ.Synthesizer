// ReSharper disable ExpressionIsAlwaysNull

namespace JJ.Business.Synthesizer.Wishes;

public partial class FlowNode
{
    // C# Operators
        
    // Operator +

    // TODO: Reconsider if these parameters need to be nullable.
        
    public static FlowNode operator +(FlowNode? a, FlowNode? b)
    {
        var _ = GetSynthWishesOrThrow(a, '+', b);
        a ??= _[0];
        b ??= _[0];
        return a.Plus(b);
    }
        
    public static FlowNode operator +(FlowNode? a, Outlet? b)
    {
        var _ = GetSynthWishesOrThrow(a, '+', b);
        a ??= _[0];
        b ??= _[0];
        return a.Plus(_[b]);
    }

    public static FlowNode operator +(Outlet? a, FlowNode? b)
    {
        var _ = GetSynthWishesOrThrow(a, '+', b);
        a ??= _[0];
        b ??= _[0];
        return _[a].Plus(b);
    }
                
    public static FlowNode operator +(FlowNode? a, double b)
    {
        var _ = GetSynthWishesOrThrow(a, '+', b);
        a ??= _[0];
        return a.Plus(b);
    }

    public static FlowNode operator +(double a, FlowNode? b)
    {
        var _ = GetSynthWishesOrThrow(a, '+', b);
        b ??= _[0];
        return _[a].Plus(b);
    }

    // Operator -
        
    public static FlowNode operator -(FlowNode? a, FlowNode? b)
    {
        var _ = GetSynthWishesOrThrow(a, '-', b);
        a ??= _[0];
        b ??= _[0];
        return a.Minus(b);
    }
        
    public static FlowNode operator -(FlowNode? a, Outlet? b)
    {
        var _ = GetSynthWishesOrThrow(a, '-', b);
        a ??= _[0];
        b ??= _[0];
        return a.Minus(_[b]);
    }
        
    public static FlowNode operator -(Outlet? a, FlowNode? b)
    {
        var _ = GetSynthWishesOrThrow(a, '-', b);
        a ??= _[0];
        b ??= _[0];
        return _[a].Minus(b);
    }
        
    public static FlowNode operator -(FlowNode? a, double b)
    {
        var _ = GetSynthWishesOrThrow(a, '-', b);
        a ??= _[0];
        return a.Minus(b);
    }
        
    public static FlowNode operator -(double a, FlowNode? b)
    {
        var _ = GetSynthWishesOrThrow(a, '-',b);
        b ??= _[0];
        return _[a].Minus(b);
    }

    // Operator *
        
    public static FlowNode operator *(FlowNode? a, FlowNode? b)
    {
        var _ = GetSynthWishesOrThrow(a, '*', b);
        a ??= _[1];
        b ??= _[1];
        return a.Times(b);
    }
        
    public static FlowNode operator *(FlowNode? a, Outlet? b)
    {
        var _ = GetSynthWishesOrThrow(a, '*', b);
        a ??= _[1];
        b ??= _[1];
        return a.Times(_[b]);
    }
        
    public static FlowNode operator *(Outlet? a, FlowNode? b)
    {
        var _ = GetSynthWishesOrThrow(a, '*', b);
        a ??= _[1];
        b ??= _[1];
        return _[a].Times(b);
    }
        
    public static FlowNode operator *(FlowNode? a, double b)
    {
        var _ = GetSynthWishesOrThrow(a, '*', b);
        a ??= _[1];
        return a.Times(b);
    }
        
    public static FlowNode operator *(double a, FlowNode? b)
    {
        var _ = GetSynthWishesOrThrow(a, '*', b);
        b ??= _[1];
        return _[a].Times(b);
    }

    // Operator /
        
    public static FlowNode operator /(FlowNode? a, FlowNode? b)
    {
        var _ = GetSynthWishesOrThrow(a, '/', b);
        a ??= _[0];
        b ??= _[1];
        return a.Divide(b);
    }
        
    public static FlowNode operator /(FlowNode? a, Outlet? b)
    {
        var _ = GetSynthWishesOrThrow(a, '/', b);
        a ??= _[0];
        b ??= _[1];
        return a.Divide(_[b]);
    }
                
    public static FlowNode operator /(Outlet? a, FlowNode? b)
    {
        var _ = GetSynthWishesOrThrow(a, '/', b);
        a ??= _[0];
        b ??= _[1];
        return _[a].Divide(b);
    }
        
    public static FlowNode operator /(FlowNode? a, double b)
    {
        var _ = GetSynthWishesOrThrow(a, '/', b);
        a ??= _[0];
        return a.Divide(b);
    }
        
    public static FlowNode operator /(double a, FlowNode? b)
    {
        var _ = GetSynthWishesOrThrow(a, '/', b);
        b ??= _[1];
        return _[a].Divide(b);
    }
    
    // Helpers
                        
    private static SynthWishes GetSynthWishesOrThrow(object? a, char op, object? b)
    {
        if (a is FlowNode fluentA) return fluentA._synthWishes;
        if (b is FlowNode fluentB) return fluentB._synthWishes;
        throw new Exception(GetNoFlowNodeMessage(a, op, b));
    }

    private static string GetNoFlowNodeMessage(object? a, char op, object? b)
    {
        string aString = a == null ? "null" : $"{a}";
        string bString = b == null ? "null" : $"{b}";
        string opString = $"{aString} {op} {bString}";
        return $"Cannot evaluate ({opString}). " +
               "A FlowNode operand is needed " +
               "for creating new operators.";
    }
}