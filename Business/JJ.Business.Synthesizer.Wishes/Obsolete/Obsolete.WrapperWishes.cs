// ReSharper disable NotResolvedInText
// ReSharper disable InvokeAsExtensionMethod

namespace JJ.Business.Synthesizer.Wishes.Obsolete;

using static WrapperUseDiscouragedMessages;

// WrapperWishes

// Moving wrapper-related extension methods here, marking them as obsolete,
// still available for compatibility where needed.

// WrapperWishes From AudioFileWishes

internal static class WrapperUseDiscouragedMessages
{
    public const string DiscouragedMessage =
        "Direct use of wrappers is discouraged. " +
        "Put the wrapper inside brackets if you can, like this: _[myWrapper] " +
        "Otherwise you can ignore this message.";
}

[Obsolete(DiscouragedMessage)]
public static class AudioFileWrapperExtension
{
    [Obsolete(DiscouragedMessage)]
    public static int SizeOfBitDepth(this SampleOperatorWrapper wrapper) 
        => wrapper.NotNull().Sample.SizeOfBitDepth();

    [Obsolete(DiscouragedMessage)]
    public static int GetBits(this SampleOperatorWrapper wrapper) 
        => wrapper.NotNull().Sample.Bits();

    [Obsolete(DiscouragedMessage)]
    public static int GetFrameSize(this SampleOperatorWrapper wrapper) 
        => wrapper.NotNull().Sample.FrameSize();

    [Obsolete(DiscouragedMessage)]
    public static int GetFrameCount(this SampleOperatorWrapper wrapper) 
        => wrapper.NotNull().Sample.FrameCount();

    /// <inheritdoc cref="_fileextension"/>
    [Obsolete(DiscouragedMessage)]
    public static string GetFileExtension(this SampleOperatorWrapper wrapper) 
        => wrapper.NotNull().Sample.FileExtension();

    [Obsolete(DiscouragedMessage)]
    public static double GetNominalMax(this SampleOperatorWrapper wrapper) 
        => wrapper.NotNull().Sample.MaxAmplitude();

    /// <inheritdoc cref="_headerlength"/>
    [Obsolete(DiscouragedMessage)]
    public static int GetHeaderLength(this SampleOperatorWrapper wrapper) 
        => wrapper.NotNull().Sample.HeaderLength();
}

// WrapperWishes From CalculationWishes

[Obsolete(DiscouragedMessage)]
public static class CalculationWrapperExtension
{
    [Obsolete(DiscouragedMessage)]
    public static double Calculate(this OperatorWrapperBase wrapper, double time, ChannelEnum channelEnum)
    {
        if (!Has(channelEnum)) throw new Exception($"{nameof(channelEnum)} not defined.");
        return Calculate(wrapper, time, channelEnum.Channel()!.Value);
    }
        
    [Obsolete(DiscouragedMessage)]
    public static double Calculate(this OperatorWrapperBase wrapper, double time = 0, int channel = 0) 
        => wrapper.NotNull().Operator.Calculate(time, channel);

    [Obsolete(DiscouragedMessage)]
    public static double Calculate(this SampleOperatorWrapper wrapper, double time, ChannelEnum channelEnum)
    {
        if (!Has(channelEnum)) throw new Exception($"{nameof(channelEnum)} not defined.");
        return Calculate(wrapper, time, channelEnum.Channel()!.Value);
    }
        
    [Obsolete(DiscouragedMessage)]
    public static double Calculate(this SampleOperatorWrapper wrapper, double time = 0, int channel = 0) 
        => wrapper.NotNull().Result.Calculate(time, channel);

    [Obsolete(DiscouragedMessage)]
    public static double Calculate(this CurveInWrapper wrapper, double time, ChannelEnum channelEnum)
    {
        if (!Has(channelEnum)) throw new Exception($"{nameof(channelEnum)} not defined.");
        return Calculate(wrapper, time, channelEnum.Channel()!.Value);
    }
        
    [Obsolete(DiscouragedMessage)]
    public static double Calculate(this CurveInWrapper wrapper, double time = 0, int channel = 0) 
        => wrapper.NotNull().Result.Calculate(time, channel);
}

// WrapperWishes From EnumWishes

[Obsolete(DiscouragedMessage)]
public static class EnumWrapperExtensions
{
    // SampleOperatorWrapper.AudioFileFormat

    [Obsolete(DiscouragedMessage)]
    public static AudioFileFormat GetAudioFormatEnumEntity(this SampleOperatorWrapper wrapper) 
        => wrapper.NotNull().Sample.NotNull().AudioFileFormat;

    [Obsolete(DiscouragedMessage)]
    public static AudioFileFormatEnum GetAudioFormat(this SampleOperatorWrapper wrapper) 
        => wrapper.NotNull().Sample.NotNull().GetAudioFileFormatEnum();

    [Obsolete(DiscouragedMessage)]
    public static void SetAudioFormatEnumEntity(this SampleOperatorWrapper wrapper, AudioFileFormat enumEntity) 
        => wrapper.NotNull().Sample.NotNull().AudioFileFormat = enumEntity;

    [Obsolete(DiscouragedMessage)]
    public static void SetAudioFormat(
        this SampleOperatorWrapper wrapper, AudioFileFormatEnum enumValue, IAudioFileFormatRepository repository)
        => wrapper.NotNull().Sample.NotNull().SetAudioFileFormatEnum(enumValue, repository);

    [Obsolete(DiscouragedMessage)]
    public static void SetAudioFormat(
        this SampleOperatorWrapper wrapper, AudioFileFormatEnum enumValue, IContext? context = null)
        => wrapper.NotNull().Sample.NotNull().AudioFormat(enumValue, context);

    // SampleOperatorWrapper.InterpolationType

    [Obsolete(DiscouragedMessage)]
    public static InterpolationType GetInterpolationEnumEntity(this SampleOperatorWrapper wrapper) 
        => wrapper.NotNull().Sample.NotNull().InterpolationType;

    [Obsolete(DiscouragedMessage)]
    public static InterpolationTypeEnum GetInterpolation(this SampleOperatorWrapper wrapper) 
        => wrapper.NotNull().Sample.NotNull().GetInterpolationTypeEnum();

    [Obsolete(DiscouragedMessage)]
    public static void SetInterpolationEnumEntity(this SampleOperatorWrapper wrapper, InterpolationType enumEntity) 
        => wrapper.NotNull().Sample.NotNull().InterpolationType = enumEntity;

    [Obsolete(DiscouragedMessage)]
    public static void SetInterpolation(
        this SampleOperatorWrapper wrapper, InterpolationTypeEnum enumValue, IInterpolationTypeRepository repository)
        => wrapper.NotNull().Sample.NotNull().SetInterpolationTypeEnum(enumValue, repository);

    [Obsolete(DiscouragedMessage)]
    public static void SetInterpolation(
        this SampleOperatorWrapper wrapper, InterpolationTypeEnum enumValue, IContext? context = null)
        => wrapper.NotNull().Sample.NotNull().SetInterpolationTypeEnum(enumValue, context);

    // SampleOperatorWrapper.SampleDataType

    [Obsolete(DiscouragedMessage)]
    public static SampleDataType GetSampleDataTypeEnumEntity(this SampleOperatorWrapper wrapper) 
        => wrapper.NotNull().Sample.NotNull().SampleDataType;

    [Obsolete(DiscouragedMessage)]
    public static SampleDataTypeEnum GetSampleDataTypeEnum(this SampleOperatorWrapper wrapper) 
        => wrapper.NotNull().Sample.NotNull().GetSampleDataTypeEnum();

    [Obsolete(DiscouragedMessage)]
    public static void SetSampleDataTypeEnumEntity(this SampleOperatorWrapper wrapper, SampleDataType enumEntity) 
        => wrapper.NotNull().Sample.NotNull().SampleDataType = enumEntity;

    [Obsolete(DiscouragedMessage)]
    public static void SetSampleDataTypeEnum(
        this SampleOperatorWrapper wrapper, SampleDataTypeEnum enumValue, ISampleDataTypeRepository repository)
        => wrapper.NotNull().Sample.NotNull().SetSampleDataTypeEnum(enumValue, repository);

    [Obsolete(DiscouragedMessage)]
    public static void SetSampleDataTypeEnum(
        this SampleOperatorWrapper wrapper, SampleDataTypeEnum enumValue, IContext? context = null)
        => wrapper.NotNull().Sample.NotNull().SetSampleDataTypeEnum(enumValue, context);

    // SampleOperatorWrapper.SpeakerSetup

    [Obsolete(DiscouragedMessage)]
    public static SpeakerSetup GetSpeakerSetupEnumEntity(this SampleOperatorWrapper wrapper) 
        => wrapper.NotNull().Sample.NotNull().SpeakerSetup;

    [Obsolete(DiscouragedMessage)]
    public static SpeakerSetupEnum GetSpeakerSetup(this SampleOperatorWrapper wrapper) 
        => wrapper.NotNull().Sample.NotNull().GetSpeakerSetupEnum();

    [Obsolete(DiscouragedMessage)]
    public static void SetSpeakerSetupEnumEntity(this SampleOperatorWrapper wrapper, SpeakerSetup enumEntity) 
        => wrapper.NotNull().Sample.NotNull().SpeakerSetup = enumEntity;

    [Obsolete(DiscouragedMessage)]
    public static void SetSpeakerSetup(
        this SampleOperatorWrapper wrapper, SpeakerSetupEnum enumValue, ISpeakerSetupRepository repository)
        => wrapper.NotNull().Sample.NotNull().SetSpeakerSetupEnum(enumValue, repository);

    [Obsolete(DiscouragedMessage)]
    public static void SetSpeakerSetup(
        this SampleOperatorWrapper wrapper, SpeakerSetupEnum enumValue, IContext? context = null)
        => wrapper.NotNull().Sample.NotNull().SetSpeakerSetupEnum(enumValue, context);

    // CurveInWrapper.NodeType

    [Obsolete(DiscouragedMessage)]
    public static NodeType? TryGetNodeTypeEnumEntity(this CurveInWrapper wrapper) 
        => wrapper.NotNull().Curve.NotNull().TryGetNodeTypeEnumEntity();

    [Obsolete(DiscouragedMessage)]
    public static NodeTypeEnum TryGetNodeType(this CurveInWrapper wrapper) 
        => EnumExtensionWishes.TryGetNodeType(wrapper.NotNull().Curve);

    [Obsolete(DiscouragedMessage)]
    public static void SetNodeTypeEnumEntity(this CurveInWrapper wrapper, NodeType nodeType) 
        => wrapper.NotNull().Curve.NotNull().SetNodeTypeEnumEntity(nodeType);

    [Obsolete(DiscouragedMessage)]
    public static void SetNodeType(
        this CurveInWrapper wrapper, NodeTypeEnum nodeTypeEnum, IContext? context = null)
    {
        EnumExtensionWishes.SetNodeType(wrapper.NotNull().Curve, nodeTypeEnum, context);
    }
}

// WrapperWishes From NameWishes

[Obsolete(DiscouragedMessage)]
public static class NameWrapperExtension
{
    /// <inheritdoc cref="_names"/>
    [Obsolete(DiscouragedMessage)]
    public static CurveInWrapper SetName(this CurveInWrapper wrapper, string name)
    {
        ThrowIfNull(wrapper);
        ThrowIfNull(wrapper.Operator());

        wrapper.Operator().SetName(name);
        wrapper.Curve.SetName(name);

        return wrapper;
    }

    /// <inheritdoc cref="_names"/>
    [Obsolete(DiscouragedMessage)]
    public static SampleOperatorWrapper SetName(this SampleOperatorWrapper wrapper, string name)
    {
        ThrowIfNull(wrapper);
        ThrowIfNull(wrapper.Operator());

        wrapper.Operator().SetName(name);
        wrapper.Sample.SetName(name);

        return wrapper;
    }

    /// <inheritdoc cref="_names"/>
    [Obsolete(DiscouragedMessage)]
    public static OperatorWrapperBase SetName(this OperatorWrapperBase wrapper, string name)
    {
        ThrowIfNull(wrapper);
        wrapper.Operator.SetName(name);
        return wrapper;
    }
}

// WrapperWishes From UnderlyingWishes

[Obsolete(DiscouragedMessage)]
public static class UnderlyingWrapperExtensions
{
    /// <inheritdoc cref="_underlyingextensions"/>
    [Obsolete(DiscouragedMessage)]
    public static Operator Operator(this SampleOperatorWrapper wrapper) 
        => wrapper.NotNull().Result.NotNull().Operator;

    /// <inheritdoc cref="_underlyingextensions"/>
    [Obsolete(DiscouragedMessage)]
    public static Operator Operator(this CurveInWrapper wrapper) 
        => wrapper.NotNull().Result.NotNull().Operator;

    /// <inheritdoc cref="_getcurvewrapper"/>
    [Obsolete(DiscouragedMessage)]
    public static CurveInWrapper GetCurveWrapper(this Inlet entity) 
        => GetCurveWrapper(entity.NotNull().Input);

    /// <inheritdoc cref="_getcurvewrapper"/>
    [Obsolete(DiscouragedMessage)]
    public static CurveInWrapper GetCurveWrapper(this Outlet entity) 
        => GetCurveWrapper(entity.NotNull().Operator);

    /// <inheritdoc cref="_getcurvewrapper"/>
    [Obsolete(DiscouragedMessage)]
    public static CurveInWrapper GetCurveWrapper(this Operator entity) 
        => new (entity.NotNull().AsCurveIn);

    /// <inheritdoc cref="_getsamplewrapper" />
    [Obsolete(DiscouragedMessage)]
    public static SampleOperatorWrapper GetSampleWrapper(this Inlet entity) 
        => GetSampleWrapper(entity.NotNull().Input);

    /// <inheritdoc cref="_getsamplewrapper" />
    [Obsolete(DiscouragedMessage)]
    public static SampleOperatorWrapper GetSampleWrapper(this Outlet entity) 
        => GetSampleWrapper(entity.NotNull().Operator);

    /// <inheritdoc cref="_getsamplewrapper" />
    [Obsolete(DiscouragedMessage)]
    public static SampleOperatorWrapper GetSampleWrapper(this Operator entity) 
        => new (entity.NotNull().AsSampleOperator);
}

// WrapperWishes From StringifyWishes

[Obsolete(DiscouragedMessage)]
public static class StringifyWrapperExtensions
{
    /// <inheritdoc cref="_stringify"/>
    [Obsolete(DiscouragedMessage)]
    public static string Stringify(this OperatorWrapperBase wrapper, bool singleLine = false, bool canOmitNameForBasicMath = false)
    {
        ThrowIfNull(wrapper);
        return new Stringifier(singleLine, canOmitNameForBasicMath).StringifyRecursive(wrapper.Operator);
    }

    /// <inheritdoc cref="_stringify"/>
    [Obsolete(DiscouragedMessage)]
    public static string Stringify(this SampleOperatorWrapper wrapper, bool singleLine = false, bool canOmitNameForBasicMath = false)
    {
        ThrowIfNull(wrapper);
        return new Stringifier(singleLine, canOmitNameForBasicMath).StringifyRecursive(wrapper.Result);
    }

    /// <inheritdoc cref="_stringify"/>
    [Obsolete(DiscouragedMessage)]
    public static string Stringify(this CurveInWrapper wrapper, bool singleLine = false, bool canOmitNameForBasicMath = false)
    {
        ThrowIfNull(wrapper);
        return new Stringifier(singleLine, canOmitNameForBasicMath).StringifyRecursive(wrapper.Result);
    }
}

// WrapperWishes From ValidationWishes

[Obsolete(DiscouragedMessage)]
public static class ValidationWrapperExtension
{
    [Obsolete(DiscouragedMessage)]
    public static Result Validate(this OperatorWrapperBase wrapper, bool recursive = true)
    {
        ThrowIfNull(wrapper);
        return wrapper.Operator.Validate(recursive);
    }

    [Obsolete(DiscouragedMessage)]
    public static Result Validate(this CurveInWrapper wrapper, bool recursive = true)
    {
        ThrowIfNull(wrapper);
        return wrapper.Result.Validate(recursive);
    }

    [Obsolete(DiscouragedMessage)]
    public static Result Validate(this SampleOperatorWrapper wrapper, bool recursive = true)
    {
        ThrowIfNull(wrapper);
        return wrapper.Result.Validate(recursive);
    }

    [Obsolete(DiscouragedMessage)]
    public static void Assert(this OperatorWrapperBase wrapper, bool recursive = true)
    {
        ThrowIfNull(wrapper);
        wrapper.Operator.Assert(recursive);
    }

    [Obsolete(DiscouragedMessage)]
    public static void Assert(this CurveInWrapper wrapper, bool recursive = true)
    {
        ThrowIfNull(wrapper);
        wrapper.Result.Assert(recursive);
    }

    [Obsolete(DiscouragedMessage)]
    public static void Assert(this SampleOperatorWrapper wrapper, bool recursive = true)
    {
        ThrowIfNull(wrapper);
        wrapper.Result.Assert(recursive);
    }

    [Obsolete(DiscouragedMessage)]
    public static IList<string> GetWarnings(this OperatorWrapperBase wrapper, bool recursive = true)
    {
        ThrowIfNull(wrapper);
        return wrapper.Operator.GetWarnings(recursive);
    }

    [Obsolete(DiscouragedMessage)]
    public static IList<string> GetWarnings(this CurveInWrapper wrapper, bool recursive = true)
    {
        ThrowIfNull(wrapper);
        return wrapper.Result.GetWarnings(recursive);
    }

    [Obsolete(DiscouragedMessage)]
    public static IList<string> GetWarnings(this SampleOperatorWrapper wrapper, bool recursive = true)
    {
        ThrowIfNull(wrapper);
        return wrapper.Result.GetWarnings(recursive);
    }
}

// From WavWishes

[Obsolete(DiscouragedMessage)]
public static class WavHeaderWrapperExtensions
{
    [Obsolete(DiscouragedMessage)]
    public static WavHeaderStruct GetWavHeader(this SampleOperatorWrapper wrapper)
    {
        ThrowIfNull(wrapper);
        return wrapper.GetInfo().ToWavHeader();
    }

    [Obsolete(DiscouragedMessage)]
    public static AudioInfoWish GetInfo(this SampleOperatorWrapper wrapper)
    {
        ThrowIfNull(wrapper);
        return wrapper.Sample.ToInfo();
    }
}