// ReSharper disable UseObjectOrCollectionInitializer
// ReSharper disable UnusedMember.Global
// ReSharper disable UnusedAutoPropertyAccessor.Global
namespace JJ.Business.Synthesizer.Tests.Helpers;

internal class SynthBoundEntities
{
    public override string ToString() => DebuggerDisplay(this);
    public required SynthWishes            SynthWishes         { get; init; }
    /// <inheritdoc cref="_synthwishesderived" />
    public required SynthWishesDerived     Derived             { get; init; }
    public required SynthWishesAccessor    SynthWishesAccessor { get; set;  }
    public required IContext               Context             { get; init; }
    public required FlowNode               FlowNode            { get; init; }
    public required FlowNode               FlowNode2           { get; init; }
    public required ConfigResolverAccessor ConfigResolver      { get; init; }
    public required ConfigSectionAccessor  ConfigSection       { get; init; }
}

internal class TapeBoundEntities
{
    public override string ToString() => DebuggerDisplay(this);
    public required Tape        Tape        { get; init; }
    public required TapeConfig  TapeConfig  { get; init; }
    public required TapeActions TapeActions { get; init; }
    public required TapeAction  TapeAction  { get; init; }
}

internal class BuffBoundEntities
{
    public override string ToString() => DebuggerDisplay(this);
    public required Buff            Buff            { get; init; }
    public required AudioFileOutput AudioFileOutput { get; init; }
    public          string          SourceFilePath  { get; set;  } = "";
    public required byte[]          SourceBytes     { get; init; }
    public required Stream          SourceStream    { get; init; }
    public required BinaryReader    BinaryReader    { get; init; }
    public          string          DestFilePath    { get; set;  } = "";
    public required byte[]          DestBytes       { get; init; }
    public required Stream          DestStream      { get; init; }
    public required BinaryWriter    BinaryWriter    { get; init; }
}
        
internal class IndependentEntities
{ 
    public override string ToString() => DebuggerDisplay(this);
    public required Sample        Sample         { get; init; }
    public required AudioInfoWish AudioInfoWish  { get; set;  }
    public required AudioFileInfo AudioFileInfo  { get; set;  }
}   

internal class ImmutableEntities
{
    readonly SynthWishes _synthWishes;
    public ImmutableEntities(SynthWishes synthWishes) => _synthWishes = synthWishes.NotNull();
    
    public override string       ToString() => DebuggerDisplay(this, _synthWishes);
    public required int                   Bits                { get; set; }
    public required int                   SizeOfBitDepth      { get; set; }
    public required SampleDataTypeEnum    SampleDataTypeEnum  { get; set; }
    public required SampleDataType?       SampleDataType      { get; set; }
    public required int                   SamplingRate        { get; set; }
    public required int                   Channels            { get; set; }
    public required SpeakerSetupEnum      SpeakerSetupEnum    { get; set; }
    public required SpeakerSetup?         SpeakerSetup        { get; set; }
    public required int?                  Channel             { get; set; }
    public required ChannelEnum           ChannelEnum         { get; set; }
    public required Channel?              ChannelEntity       { get; set; }
    public required Type                  Type                { get; set; }
    public required InterpolationTypeEnum Interpolation       { get; set; }
    public required InterpolationType?    InterpolationEntity { get; set; }
    public required AudioFileFormatEnum   AudioFormat         { get; set; }
    public required AudioFileFormat?      AudioFormatEntity   { get; set; }
    public required double                AudioLength         { get; set; }
    public required WavHeaderStruct       WavHeader           { get; set; }
    public required string                FileExtension       { get; set; }
    public required int                   CourtesyFrames      { get; set; }
    public required int                   CourtesyBytes       { get; set; }
    public required int                   FrameSize           { get; set; }
    public required (int bits,      int channels, int samplingRate, int frameCount) InfoTupleWithInts    { get; set; }
    public required (Type bitsType, int channels, int samplingRate, int frameCount) InfoTupleWithType    { get; set; }
    public required (               int channels, int samplingRate, int frameCount) InfoTupleWithoutBits { get; set; }
    public required (SampleDataTypeEnum bitsEnum,   SpeakerSetupEnum channelsEnum,   int samplingRate, int frameCount) InfoTupleWithEnums    { get; set; }
    public required (SampleDataType?    bitsEntity, SpeakerSetup?    channelsEntity, int samplingRate, int frameCount) InfoTupleWithEntities { get; set; }
}

internal class TapeEntities
{
    public override string ToString() => DebuggerDisplay(this);
    public required TapeBoundEntities   TapeBound   { get; set; }
    public required BuffBoundEntities   BuffBound   { get; set; }
    public required IndependentEntities Independent { get; set; } // Independent after Taping
    public required ImmutableEntities   Immutable   { get; set; }
}

internal class TestEntities : TapeEntities, IDisposable
{   
    public const int HighPerfHz = 8;
    
    public override string ToString() => DebuggerDisplay(this);
    public required SynthBoundEntities SynthBound { get; init; }
    public IList<TapeEntities> ChannelEntities { get; private set; }  // Channel-Tape-Bound

    [SetsRequiredMembers]
    public TestEntities([CallerMemberName] string name = "")
    {
        SynthBound = InitSynthBound(default, default, name);
        (TapeBound, BuffBound, Independent, Immutable, ChannelEntities) = StaticRecord(SynthBound);
    }

    [SetsRequiredMembers]
    public TestEntities(Action<SynthWishes> initialize, [CallerMemberName] string name = "")
    {
        SynthBound = InitSynthBound(initialize, default, name);
        (TapeBound, BuffBound, Independent, Immutable, ChannelEntities) = StaticRecord(SynthBound);
    }

    [SetsRequiredMembers]
    public TestEntities(IContext context, [CallerMemberName] string name = "")
    {
        SynthBound = InitSynthBound(default, context, name);
        (TapeBound, BuffBound, Independent, Immutable, ChannelEntities) = StaticRecord(SynthBound);
    }

    [SetsRequiredMembers]
    public TestEntities(Action<SynthWishes> initialize, IContext context, [CallerMemberName] string name = "")
    {
        SynthBound = InitSynthBound(initialize, context, name);
        (TapeBound, BuffBound, Independent, Immutable, ChannelEntities) = StaticRecord(SynthBound);
    }

    // Name in Front
    
    [SetsRequiredMembers]
    public TestEntities(string name, Action<SynthWishes> initialize)
    {
        SynthBound = InitSynthBound(initialize, default, name);
        (TapeBound, BuffBound, Independent, Immutable, ChannelEntities) = StaticRecord(SynthBound);
    }

    [SetsRequiredMembers]
    public TestEntities(string name, IContext context)
    {
        SynthBound = InitSynthBound(default, context, name);
        (TapeBound, BuffBound, Independent, Immutable, ChannelEntities) = StaticRecord(SynthBound);
    }

    [SetsRequiredMembers]
    public TestEntities(string name, Action<SynthWishes> initialize, IContext context)
    {
        SynthBound = InitSynthBound(initialize, context, name);
        (TapeBound, BuffBound, Independent, Immutable, ChannelEntities) = StaticRecord(SynthBound);
    }

    // WithDisk
    
    [SetsRequiredMembers]
    public TestEntities(Action<SynthWishes> initialize, bool withDisk, [CallerMemberName] string name = "")
    {
        SynthBound = InitSynthBound(initialize, default, name);
        (TapeBound, BuffBound, Independent, Immutable, ChannelEntities) = StaticRecord(SynthBound, withDisk);
    }

    [SetsRequiredMembers]
    public TestEntities(IContext context, bool withDisk, [CallerMemberName] string name = "")
    {
        SynthBound = InitSynthBound(default, context, name);
        (TapeBound, BuffBound, Independent, Immutable, ChannelEntities) = StaticRecord(SynthBound, withDisk);
    }

    [SetsRequiredMembers]
    public TestEntities(Action<SynthWishes> initialize, IContext context, bool withDisk, [CallerMemberName] string name = "")
    {
        SynthBound = InitSynthBound(initialize, context, name);
        (TapeBound, BuffBound, Independent, Immutable, ChannelEntities) = StaticRecord(SynthBound, withDisk);
    }

    // WithDisk in Front
    
    [SetsRequiredMembers]
    public TestEntities(bool withDisk, [CallerMemberName] string name = "")
    {
        SynthBound = InitSynthBound(default, default, name);
        (TapeBound, BuffBound, Independent, Immutable, ChannelEntities) = StaticRecord(SynthBound, withDisk);
    }

    [SetsRequiredMembers]
    public TestEntities(bool withDisk, Action<SynthWishes> initialize, [CallerMemberName] string name = "")
    {
        SynthBound = InitSynthBound(initialize, default, name);
        (TapeBound, BuffBound, Independent, Immutable, ChannelEntities) = StaticRecord(SynthBound, withDisk);
    }

    public static SynthBoundEntities InitSynthBound(Action<SynthWishes>? initialize, IContext? context = null, [CallerMemberName] string name = "")
    {
        var synthWishes = new SynthWishes(context);
        var synthWishesInherited = new SynthWishesDerived(synthWishes);
        var synthWishesAccessor = new SynthWishesAccessor(synthWishes);
        synthWishesAccessor._config._section = CreateConfigSectionWithDefaults();

        initialize?.Invoke(synthWishes);

        var synthBound = new SynthBoundEntities
        {
            SynthWishes         = synthWishes,
            SynthWishesAccessor = synthWishesAccessor,
            Derived             = synthWishesInherited,
            Context             = synthWishes.Context,
            ConfigResolver      = synthWishesAccessor._config,
            ConfigSection       = synthWishesAccessor._config._section,
            FlowNode            = synthWishes.Sine().SetName(name),
            FlowNode2           = (synthWishes.Sine() / 2).SetName(name),
        };

        return synthBound;
    }
    
    private static ConfigSectionAccessor CreateConfigSectionWithDefaults()
    {
        var configSection = new ConfigSectionAccessor
        {
            Bits                   = DefaultBits,
            Channels               = DefaultChannels,
            SamplingRate           = DefaultSamplingRate,
            AudioFormat            = DefaultAudioFormat,
            Interpolation          = DefaultInterpolation,
            CourtesyFrames         = DefaultCourtesyFrames,
            NoteLength             = DefaultNoteLength,
            BarLength              = DefaultBarLength,
            BeatLength             = DefaultBeatLength,
            AudioLength            = DefaultAudioLength,
            LeadingSilence         = DefaultLeadingSilence,
            TrailingSilence        = DefaultTrailingSilence,
            AudioPlayback          = DefaultAudioPlayback,
            DiskCache              = DefaultDiskCache,
            MathBoost              = DefaultMathBoost,
            ParallelProcessing     = DefaultParallelProcessing,
            PlayAllTapes           = DefaultPlayAllTapes,
            LeafCheckTimeOut       = DefaultLeafCheckTimeOut,
            TimeOutAction          = DefaultTimeOutAction,
            FileExtensionMaxLength = DefaultFileExtensionMaxLength,
            NCrunch = new ConfigToolingElementAccessor
            {
                AudioPlayback           = DefaultToolingAudioPlayback,
                ImpersonationMode       = DefaultToolingImpersonationMode,
                SamplingRate            = DefaultNCrunchSamplingRate,
            },
            AzurePipelines = new ConfigToolingElementAccessor
            {
                AudioPlayback           = DefaultToolingAudioPlayback,
                ImpersonationMode       = DefaultToolingImpersonationMode,
                SamplingRate            = DefaultAzurePipelinesSamplingRate,
            }
        };
        
        return configSection;
    }
    
    public void Record(bool withDisk = false) => (TapeBound, BuffBound, Independent, Immutable, ChannelEntities) = StaticRecord(SynthBound, withDisk);

    private static(
        TapeBoundEntities   tapeBound,
        BuffBoundEntities   buffBound,
        IndependentEntities independent,
        ImmutableEntities   immutable,
        IList<TapeEntities> channelEntities) 
        StaticRecord(
            SynthBoundEntities  synthBound,
            bool withDisk = false
        )
    {
        int channelCount = synthBound.SynthWishes.GetChannels;
        var channelEntities = new TapeEntities[channelCount];

        TapeBoundEntities?   tapeBound   = null;
        BuffBoundEntities?   buffBound   = null;
        IndependentEntities? independent = null;
        ImmutableEntities?   immutable   = null;
        
        // Record
        synthBound.SynthWishes.RunOnThisOne(() => (synthBound.SynthWishes.GetChannel == 0 ? synthBound.FlowNode : synthBound.FlowNode2)
            .AfterRecord(t =>
            {
                // Main-Level Tape (Stereo Tape?)
                tapeBound = new TapeBoundEntities
                {
                    Tape        = t,
                    TapeConfig  = t.Config,
                    TapeActions = t.Actions,
                    TapeAction  = t.Actions.AfterRecord
                };
                
                buffBound = new BuffBoundEntities
                {
                    Buff            = t.Buff,
                    AudioFileOutput = t.UnderlyingAudioFileOutput.NotNull(),
                    SourceBytes     = t.Buff.Bytes,
                    SourceStream    = new MemoryStream(t.Buff.Bytes),
                    BinaryReader    = new BinaryReader(new MemoryStream(t.Buff.Bytes)),
                    DestBytes       = new byte[t.Buff.Bytes.Length],
                    DestStream      = new MemoryStream(),
                    BinaryWriter    = new BinaryWriter(new MemoryStream())
                };
                
                independent = new IndependentEntities
                {
                    Sample        = t.UnderlyingSample.NotNull(),
                    AudioInfoWish = t.ToInfo(),
                    AudioFileInfo = t.ToInfo().ToLegacy()
                };
                
                immutable = new ImmutableEntities(synthBound.SynthWishes)
                {
                    Bits                  = t.Config.Bits,
                    SizeOfBitDepth        = t.Config.SizeOfBitDepth(),
                    SampleDataTypeEnum    = t.UnderlyingSample.GetSampleDataTypeEnum(),
                    SampleDataType        = t.UnderlyingSample.SampleDataType,
                    SamplingRate          = t.Config.SamplingRate,
                    Channels              = t.Config.Channels,
                    SpeakerSetupEnum      = t.UnderlyingSample.GetSpeakerSetupEnum(),
                    SpeakerSetup          = t.UnderlyingSample.SpeakerSetup,
                    Channel               = t.Config.Channel,
                    ChannelEnum           = t.Config.Channel.ChannelToEnum(t.Config.Channels),
                    ChannelEntity         = t.Config.Channel.ChannelToEntity(t.Config.Channels, synthBound.Context),
                    Type                  = t.Config.Bits.BitsToType(),
                    Interpolation         = t.Config.Interpolation,
                    InterpolationEntity   = t.UnderlyingSample.InterpolationType,
                    AudioFormat           = t.Config.AudioFormat,
                    AudioFormatEntity     = t.UnderlyingSample.AudioFileFormat,
                    AudioLength           = t.Duration,
                    WavHeader             = t.Config.AudioFormat == Wav ? t.UnderlyingSample.ToWavHeader() : default,
                    FileExtension         = ResolveFileExtension(t.Config.AudioFormat),
                    CourtesyFrames        = t.Config.CourtesyFrames,
                    CourtesyBytes         = t.Config.CourtesyBytes(),
                    FrameSize             = t.Config.FrameSize(),
                    InfoTupleWithInts     = (t.Config.Bits,              t.Config.Channels, t.Config.SamplingRate, t.Config.FrameCount()),
                    InfoTupleWithType     = (t.Config.Bits.BitsToType(), t.Config.Channels, t.Config.SamplingRate, t.Config.FrameCount()),
                    InfoTupleWithoutBits  = (                            t.Config.Channels, t.Config.SamplingRate, t.Config.FrameCount()),
                    InfoTupleWithEnums    = (t.UnderlyingSample.GetSampleDataTypeEnum(), t.UnderlyingSample.GetSpeakerSetupEnum(), t.Config.SamplingRate, t.Config.FrameCount()),
                    InfoTupleWithEntities = (t.UnderlyingSample.SampleDataType, t.UnderlyingSample.SpeakerSetup, t.Config.SamplingRate, t.Config.FrameCount())
                };
            })
            .AfterRecordChannel(t =>
            {
                // Channel-Bound Tapes
                channelEntities[t.i] = new TapeEntities()
                {
                    TapeBound = new TapeBoundEntities
                    {
                        Tape        = t,
                        TapeConfig  = t.Config,
                        TapeActions = t.Actions,
                        TapeAction  = t.Actions.AfterRecordChannel
                    },
                    
                    BuffBound = new BuffBoundEntities
                    {
                        Buff            = t.Buff,
                        AudioFileOutput = t.UnderlyingAudioFileOutput.NotNull(),
                        SourceBytes     = t.Buff.Bytes,
                        SourceStream    = new MemoryStream(t.Buff.Bytes),
                        BinaryReader    = new BinaryReader(new MemoryStream(t.Buff.Bytes)),
                        DestBytes       = new byte[t.Buff.Bytes.Length],
                        DestStream      = new MemoryStream(),
                        BinaryWriter    = new BinaryWriter(new MemoryStream())
                    },
                    
                    // Independent after Taping Channel
                    Independent = new IndependentEntities
                    {
                        Sample        = t.UnderlyingSample.NotNull(),
                        AudioInfoWish = t.ToInfo(),
                        AudioFileInfo = t.ToInfo().ToLegacy()
                    },
                    
                    // Immutables for Channel
                    Immutable = new ImmutableEntities(synthBound.SynthWishes)
                    {
                        Bits                  = t.Config.Bits,
                        SizeOfBitDepth        = t.Config.SizeOfBitDepth(),
                        SampleDataTypeEnum    = t.UnderlyingSample.GetSampleDataTypeEnum(),
                        SampleDataType        = t.UnderlyingSample.SampleDataType,
                        SamplingRate          = t.Config.SamplingRate,
                        Channels              = t.Config.Channels,
                        SpeakerSetupEnum      = t.UnderlyingSample.GetSpeakerSetupEnum(),
                        SpeakerSetup          = t.UnderlyingSample.SpeakerSetup,
                        Channel               = t.Config.Channel,
                        ChannelEnum           = t.Config.Channel.ChannelToEnum(t.Config.Channels),
                        ChannelEntity         = t.Config.Channel.ChannelToEntity(t.Config.Channels, synthBound.Context),
                        Type                  = t.Config.Bits.BitsToType(),
                        Interpolation         = t.Config.Interpolation,
                        InterpolationEntity   = t.UnderlyingSample.InterpolationType,
                        AudioFormat           = t.Config.AudioFormat,
                        AudioFormatEntity     = t.UnderlyingSample.AudioFileFormat,
                        AudioLength           = t.Duration,
                        WavHeader             = t.Config.AudioFormat == Wav ? t.UnderlyingSample.ToWavHeader() : default,
                        FileExtension         = ResolveFileExtension(t.Config.AudioFormat),
                        CourtesyFrames        = t.Config.CourtesyFrames,
                        CourtesyBytes         = t.Config.CourtesyBytes(),
                        FrameSize             = t.Config.FrameSize(),
                        InfoTupleWithInts     = (t.Config.Bits,              t.Config.Channels, t.Config.SamplingRate, t.Config.FrameCount()),
                        InfoTupleWithType     = (t.Config.Bits.BitsToType(), t.Config.Channels, t.Config.SamplingRate, t.Config.FrameCount()),
                        InfoTupleWithoutBits  = (                            t.Config.Channels, t.Config.SamplingRate, t.Config.FrameCount()),
                        InfoTupleWithEnums    = (t.UnderlyingSample.GetSampleDataTypeEnum(), t.UnderlyingSample.GetSpeakerSetupEnum(), t.Config.SamplingRate, t.Config.FrameCount()),
                        InfoTupleWithEntities = (t.UnderlyingSample.SampleDataType, t.UnderlyingSample.SpeakerSetup, t.Config.SamplingRate, t.Config.FrameCount())
                    }
                };
            }));
        
        IsNotNull(tapeBound);
        IsNotNull(tapeBound.Tape);
        IsNotNull(tapeBound.TapeConfig);
        IsNotNull(tapeBound.TapeActions);
        IsNotNull(tapeBound.TapeAction);
        
        IsNotNull(buffBound);
        IsNotNull(buffBound.Buff);
        IsNotNull(buffBound.Buff.Bytes);
        IsNotNull(buffBound.AudioFileOutput);
        
        IsNotNull(independent);
        IsNotNull(independent.Sample);
        IsNotNull(independent.AudioInfoWish);
        IsNotNull(independent.AudioFileInfo);

        IsNotNull(immutable);
        IsNotNull(immutable.SampleDataType);
        IsNotNull(immutable.Type);
        IsNotNull(immutable.SpeakerSetup);
        // Is nullable: Immutable.ChannelEntity
        IsNotNull(immutable.InterpolationEntity);
        IsNotNull(immutable.AudioFormatEntity);
        // TODO: Assert other types of being filled in.
        // Isolate in Assert method and execute once for this tape results and once for the synth-central ones below.
        
        // Written by tape; make them SynthBound again
        independent.AudioInfoWish         = synthBound.SynthWishes.ToInfo();
        independent.AudioFileInfo         = synthBound.SynthWishes.ToInfo().ToLegacy();
        immutable  .Bits                  = synthBound.SynthWishes.GetBits;
        immutable  .SizeOfBitDepth        = synthBound.SynthWishes.GetSizeOfBitDepth();
        immutable  .SampleDataTypeEnum    = synthBound.SynthWishes.GetBits.BitsToEnum();
        immutable  .SampleDataType        = synthBound.SynthWishes.GetBits.BitsToEntity(synthBound.Context);
        immutable  .SamplingRate          = synthBound.SynthWishes.GetSamplingRate;
        immutable  .Channels              = synthBound.SynthWishes.GetChannels;
        immutable  .SpeakerSetupEnum      = synthBound.SynthWishes.GetChannels.ChannelsToEnum();
        immutable  .SpeakerSetup          = synthBound.SynthWishes.GetChannels.ChannelsToEntity(synthBound.Context);
        immutable  .Channel               = synthBound.SynthWishes.GetChannel;
        immutable  .ChannelEnum           = synthBound.SynthWishes.GetChannel.ChannelToEnum(synthBound.SynthWishes.GetChannels);
        immutable  .ChannelEntity         = synthBound.SynthWishes.GetChannel.ChannelToEntity(synthBound.SynthWishes.GetChannels, synthBound.SynthWishes.Context);
        immutable  .Type                  = synthBound.SynthWishes.GetBits.BitsToType();
        immutable  .Interpolation         = synthBound.SynthWishes.GetInterpolation;
        immutable  .InterpolationEntity   = synthBound.SynthWishes.GetInterpolation.ToEntity(synthBound.Context);
        immutable  .AudioFormat           = synthBound.SynthWishes.GetAudioFormat;
        immutable  .AudioFormatEntity     = synthBound.SynthWishes.GetAudioFormat.ToEntity(synthBound.Context);
        immutable  .AudioLength           = synthBound.SynthWishes.GetAudioLength.Value;
        immutable  .WavHeader             = synthBound.SynthWishes.GetAudioFormat == Wav ? synthBound.SynthWishes.ToWavHeader() : default;
        immutable  .FileExtension         = ResolveFileExtension(synthBound.SynthWishes.GetAudioFormat);
        immutable  .CourtesyFrames        = synthBound.SynthWishes.GetCourtesyFrames;
        immutable  .CourtesyBytes         = synthBound.SynthWishes.GetCourtesyBytes;
        immutable  .FrameSize             = synthBound.SynthWishes.GetFrameSize;
        immutable  .InfoTupleWithInts     = (synthBound.SynthWishes.GetBits, synthBound.SynthWishes.GetChannels, synthBound.SynthWishes.GetSamplingRate, synthBound.SynthWishes.FrameCount());
        immutable  .InfoTupleWithType     = (synthBound.SynthWishes.GetBits.BitsToType(), synthBound.SynthWishes.GetChannels, synthBound.SynthWishes.GetSamplingRate, synthBound.SynthWishes.FrameCount());
        immutable  .InfoTupleWithoutBits  = (synthBound.SynthWishes.GetChannels, synthBound.SynthWishes.GetSamplingRate, synthBound.SynthWishes.FrameCount());
        immutable  .InfoTupleWithEnums    = (synthBound.SynthWishes.GetBits.BitsToEnum(), synthBound.SynthWishes.GetChannels.ChannelsToEnum(), synthBound.SynthWishes.GetSamplingRate, synthBound.SynthWishes.FrameCount());
        immutable  .InfoTupleWithEntities = (synthBound.SynthWishes.GetBits.BitsToEntity(synthBound.Context), synthBound.SynthWishes.GetChannels.ChannelsToEntity(synthBound.Context), synthBound.SynthWishes.GetSamplingRate, synthBound.SynthWishes.FrameCount());
        
        // Save as files after
        if (withDisk)
        {
            lock (_lockAroundFileIOJustInCase)
            {
                // SourceFilePath
                string filePathBase = tapeBound.Tape.GetFilePath(buffBound.Buff.FilePath);
                buffBound.Buff.Save(filePathBase);
                buffBound.SourceFilePath = buffBound.Buff.FilePath;
                
                // DestFilePath
                Stream? tempStream = null;
                try
                {
                    (buffBound.DestFilePath, tempStream) = CreateSafeFileStream(filePathBase);
                     buffBound.DestFilePath.LogFileAction(synthBound.SynthWishes);
                }
                finally
                {
                    tempStream?.Dispose(); // Just for file creation.
                }
            }
        }

        return (tapeBound, buffBound, independent, immutable, channelEntities);
    }
        
    private static readonly Lock _lockAroundFileIOJustInCase = new();

    public bool Disposed { get; private set; }
    
    public void Dispose()
    {
        if (Disposed) return;
        Disposed = true;
        
        // ReSharper disable ConditionalAccessQualifierIsNonNullableAccordingToAPIContract
        BuffBound?.DestStream?.Dispose();
        BuffBound?.BinaryWriter?.Dispose();
    
        // ReSharper disable once ConditionIsAlwaysTrueOrFalseAccordingToNullableAPIContract
        if (ChannelEntities != null)
        {
            foreach (var tapeEntities in ChannelEntities)
            {
                tapeEntities?.BuffBound?.DestStream?.Dispose();
                tapeEntities?.BuffBound?.BinaryWriter?.Dispose();
            }
        }
        
        SuppressFinalize(this);
    }

    ~TestEntities() => Dispose();
}
