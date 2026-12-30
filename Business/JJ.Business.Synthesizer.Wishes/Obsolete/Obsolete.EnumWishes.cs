namespace JJ.Business.Synthesizer.Wishes.Obsolete;

using static ObsoleteEnumWishesMessages;

internal static class ObsoleteEnumWishesMessages
{
    public const string DiscouragedMessage = 
        "Direct use of enum-like entities is discouraged. Use for legacy purposes. " +
        "Prefer using integers or enums directly, like AudioFormat/AudioFileFormatEnum," +
        "integer Bits, and int instead of ChannelEnum. ";
}

[Obsolete(DiscouragedMessage)]
public static class ObsoleteEnumToEntityWishes
{

    [Obsolete(DiscouragedMessage)]
    public static Channel? ToEntity(this ChannelEnum enumValue, IContext context)
    {
        if (enumValue == default) return default;
        var repository = CreateRepository<IChannelRepository>(context);
        return repository.Get((int)enumValue);
    }

    [Obsolete(DiscouragedMessage)]
    public static NodeType? ToEntity(this NodeTypeEnum enumValue, IContext context)
    {
        if (enumValue == default) return default;
        var repository = CreateRepository<INodeTypeRepository>(context);
        return repository.Get((int)enumValue);
    }

    [Obsolete(DiscouragedMessage)]
    public static SampleDataType? ToEntity(this SampleDataTypeEnum enumValue, IContext context)
    {
        if (enumValue == default) return default;
        var repository = CreateRepository<ISampleDataTypeRepository>(context);
        return repository.Get((int)enumValue);
    }

    [Obsolete(DiscouragedMessage)]
    public static SpeakerSetup? ToEntity(this SpeakerSetupEnum enumValue, IContext context)
    {
        if (enumValue == default) return default;
        var repository = CreateRepository<ISpeakerSetupRepository>(context);
        return repository.Get((int)enumValue);
    }
}
    
    
[Obsolete(DiscouragedMessage)]
public static class ObsoleteEntityToEnumWishes
{
    [Obsolete(DiscouragedMessage)]
    public static ChannelEnum ToEnum(this Channel? enumEntity)
    {
        if (enumEntity == default) return default;
        return (ChannelEnum)enumEntity.ID;
    }

    [Obsolete(DiscouragedMessage)]
    public static NodeTypeEnum ToEnum(this NodeType? enumEntity)
    {
        if (enumEntity == default) return default;
        return (NodeTypeEnum)enumEntity.ID;
    }

    [Obsolete(DiscouragedMessage)]
    public static SampleDataTypeEnum ToEnum(this SampleDataType? enumEntity)
    {
        if (enumEntity == default) return default;
        return (SampleDataTypeEnum)enumEntity.ID;
    }

    [Obsolete(DiscouragedMessage)]
    public static SpeakerSetupEnum ToEnum(this SpeakerSetup? enumEntity)
    {
        if (enumEntity == default) return default;
        return (SpeakerSetupEnum)enumEntity.ID;
    }
}

/// <inheritdoc cref="_setenumwishes"/>
[Obsolete(DiscouragedMessage)]
public static class ObsoleteEnumSetterWishes
{
    // AudioFileOutput
        
    [Obsolete(DiscouragedMessage)]
    public static void SetSampleDataTypeEnum(this AudioFileOutput audioFileOutput, SampleDataTypeEnum enumValue, IContext? context = null)
    {
        ThrowIfNull(audioFileOutput);
        var repository = CreateRepository<ISampleDataTypeRepository>(context);
        audioFileOutput.SetSampleDataTypeEnum(enumValue, repository);
    }
        
    // Sample
        
    [Obsolete(DiscouragedMessage)]
    public static void SetSampleDataTypeEnum(this Sample sample, SampleDataTypeEnum enumValue, IContext? context = null)
    {
        ThrowIfNull(sample);
        var repository = CreateRepository<ISampleDataTypeRepository>(context);
        sample.SetSampleDataTypeEnum(enumValue, repository);
    }

    [Obsolete(DiscouragedMessage)]
    public static void SetSpeakerSetupEnum(this Sample sample, SpeakerSetupEnum enumValue, IContext? context = null)
    {
        ThrowIfNull(sample);
        var repository = CreateRepository<ISpeakerSetupRepository>(context);
        sample.SetSpeakerSetupEnum(enumValue, repository);
    }
}

// To ID

[Obsolete(DiscouragedMessage)]
public static class ObsoleteEnumToIDWishes
{
    [Obsolete(DiscouragedMessage)]
    public static int ToID(this ChannelEnum enumValue) => (int)enumValue;
    [Obsolete(DiscouragedMessage)]
    public static int ToID(this SampleDataTypeEnum enumValue) => (int)enumValue;
    [Obsolete(DiscouragedMessage)]
    public static int ToID(this SpeakerSetupEnum enumValue) => (int)enumValue;
}

[Obsolete(DiscouragedMessage)]
public static class ObsoleteSpecialEnumWishes
{
    // ToIndex for ChannelEnum

    // SpeakerSetupChannel by Channel

    [Obsolete(DiscouragedMessage)]
    public static SpeakerSetupChannel? TryGetSpeakerSetupChannel(
        this SpeakerSetup speakerSetup, Channel channel)
    {
        ThrowIfNull(speakerSetup);
        ThrowIfNull(channel);
        return speakerSetup.TryGetSpeakerSetupChannel(channel.ToEnum());
    }

    [Obsolete(DiscouragedMessage)]
    public static SpeakerSetupChannel GetSpeakerSetupChannel(
        this SpeakerSetup speakerSetup, Channel channel)
    {
        ThrowIfNull(speakerSetup);
        ThrowIfNull(channel);
        return speakerSetup.GetSpeakerSetupChannel(channel.ToEnum());
    }

    // AudioFileOutputChannel by Channel

    [Obsolete(DiscouragedMessage)]
    public static AudioFileOutputChannel GetAudioFileOutputChannel(
        this AudioFileOutput parent, Channel channel)
    {
        AudioFileOutputChannel? child = TryGetAudioFileOutputChannel(parent, channel);

        if (child == null)
        {
            throw new Exception($"{nameof(AudioFileOutputChannel)} not found for " +
                                $"{nameof(channel)} '{channel.ToEnum()}'.");
        }

        return child;
    }

    [Obsolete(DiscouragedMessage)]
    public static AudioFileOutputChannel? TryGetAudioFileOutputChannel(
        this AudioFileOutput parent, Channel channel)
    {
        ThrowIfNull(parent);
        ThrowIfNull(channel);

        var children = parent.AudioFileOutputChannels
            .Where(x => x.Index == channel.Index)
            .ToArray();

        switch (children.Length)
        {
            case 1: return children[0];
            case 0: return null;
            default:
                throw new Exception($"Multiple {nameof(AudioFileOutputChannel)}s not found with " +
                                    $"{nameof(channel)} '{channel.ToEnum()}'.");
        }
    }
 
    // SetNodeType for whole Curve
    
    /// <inheritdoc cref="_setnodetype"/>
    public static void SetNodeTypeEnumEntity(this Curve curve, NodeType nodeType)
    {
        ThrowIfNull(curve);
        ThrowIfNull(nodeType);
        curve.Nodes.ForEach(x => x.NodeType = nodeType);
    }
    
    /// <inheritdoc cref="_trygetnodetype"/>
    public static NodeType? TryGetNodeTypeEnumEntity(this Curve curve)
    {
        ThrowIfNull(curve);

        IList<NodeType> distinctNodeTypes =
        [
            .. curve.Nodes.Select(x => x.NodeType)
                          .GroupBy(x => x.ID)
                          .Select(x => x.First())
        ];

        if (distinctNodeTypes.Count == 1)
        {
            return distinctNodeTypes[0];
        }
        else
        {
            return null;
        }
    }
}