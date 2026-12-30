namespace JJ.Business.Synthesizer.Wishes.Obsolete;

using static ObsoleteCalculationWishesMessages;

internal static class ObsoleteCalculationWishesMessages
{
    public const string DiscouragedMessage = 
        "The use of Channel entities and ChannelEnum is discouraged. " +
        "Use the integers 0 and 1 instead. 0 is center channel in case of mono, " +
        "and in case of stereo, left is 0 and right is 1.";
}

[Obsolete(DiscouragedMessage)]
public static class ObsoleteCalculationExtensionWishes
{
    [Obsolete(DiscouragedMessage)]
    public static double Calculate(this Sample sample, double time, Channel channel)
    {
        ThrowIfNull(sample);
        ThrowIfNull(channel);
        return sample.Calculate(time, channel.Index);
    }

    [Obsolete(DiscouragedMessage)]
    public static double Calculate(this Sample sample, double time, ChannelEnum channelEnum)
    {
        ThrowIfNull(sample);
        if (!Has(channelEnum)) throw new Exception($"{nameof(channelEnum)} not defined.");
        return sample.Calculate(time, channelEnum.Channel()!.Value);
    }
        
    [Obsolete(DiscouragedMessage)]
    public static double Calculate(this Outlet outlet, double time, ChannelEnum channelEnum)
    {
        ThrowIfNull(outlet);
        if (!Has(channelEnum)) throw new Exception($"{nameof(channelEnum)} not defined.");
        return outlet.Calculate(time, channelEnum.Channel()!.Value);
    }
        
    [Obsolete(DiscouragedMessage)]
    public static double Calculate(this Operator op, double time, ChannelEnum channelEnum)
    {
        ThrowIfNull(op);
        if (!Has(channelEnum)) throw new Exception($"{nameof(channelEnum)} not defined.");
        return op.Calculate(time, channelEnum.Channel()!.Value);
    }
                
    [Obsolete(DiscouragedMessage)]
    public static double Calculate(this FlowNode flowNode, double time, ChannelEnum channelEnum)
    {
        ThrowIfNull(flowNode);
        return flowNode.UnderlyingOutlet.Calculate(time, channelEnum);
    }
}