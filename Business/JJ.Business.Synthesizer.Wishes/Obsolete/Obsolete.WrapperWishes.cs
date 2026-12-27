// ReSharper disable NotResolvedInText
// ReSharper disable InvokeAsExtensionMethod

namespace JJ.Business.Synthesizer.Wishes.Obsolete;

using static WrappersObsoleteMessages;

// WrapperWishes

// Moving wrapper-related extension methods here, marking them as obsolete,
// still available for compatibility where needed.

// WrapperWishes From AudioFileWishes

internal static class WrappersObsoleteMessages
{
    public const string ObsoleteMessage =
        "Direct use of wrappers is discouraged. " +
        "Put the wrapper inside brackets if you can, like this: _[myWrapper] " +
        "Otherwise you can ignore this message.";
}

[Obsolete(ObsoleteMessage)]
public static class AudioFileWrapperExtension
{
    [Obsolete(ObsoleteMessage)]
    public static int SizeOfBitDepth(this SampleOperatorWrapper wrapper)
    {
        if (wrapper == null) throw new ArgumentNullException(nameof(wrapper));
        return wrapper.Sample.SizeOfBitDepth();
    }

    [Obsolete(ObsoleteMessage)]
    public static int GetBits(this SampleOperatorWrapper wrapper)
    {
        if (wrapper == null) throw new ArgumentNullException(nameof(wrapper));
        return wrapper.Sample.Bits();
    }

    [Obsolete(ObsoleteMessage)]
    public static int GetFrameSize(this SampleOperatorWrapper wrapper)
    {
        if (wrapper == null) throw new ArgumentNullException(nameof(wrapper));
        return wrapper.Sample.FrameSize();
    }

    [Obsolete(ObsoleteMessage)]
    public static int GetFrameCount(this SampleOperatorWrapper wrapper)
    {
        if (wrapper == null) throw new ArgumentNullException(nameof(wrapper));
        return wrapper.Sample.FrameCount();
    }

    /// <inheritdoc cref="_fileextension"/>
    [Obsolete(ObsoleteMessage)]
    public static string GetFileExtension(this SampleOperatorWrapper wrapper)
    {
        if (wrapper == null) throw new ArgumentNullException(nameof(wrapper));
        return wrapper.Sample.FileExtension();
    }

    [Obsolete(ObsoleteMessage)]
    public static double GetNominalMax(this SampleOperatorWrapper wrapper)
    {
        if (wrapper == null) throw new ArgumentNullException(nameof(wrapper));
        return wrapper.Sample.MaxAmplitude();
    }

    /// <inheritdoc cref="_headerlength"/>
    [Obsolete(ObsoleteMessage)]
    public static int GetHeaderLength(this SampleOperatorWrapper wrapper)
    {
        if (wrapper == null) throw new ArgumentNullException(nameof(wrapper));
        return wrapper.Sample.HeaderLength();
    }
}

// WrapperWishes From CalculationWishes

[Obsolete(ObsoleteMessage)]
public static class CalculationWrapperExtension
{
    [Obsolete(ObsoleteMessage)]
    public static double Calculate(this OperatorWrapperBase wrapper, double time, ChannelEnum channelEnum)
    {
        if (!Has(channelEnum)) throw new Exception($"{nameof(channelEnum)} not defined.");
        return Calculate(wrapper, time, channelEnum.Channel().Value);
    }
        
    [Obsolete(ObsoleteMessage)]
    public static double Calculate(this OperatorWrapperBase wrapper, double time = 0, int channel = 0)
    {
        if (wrapper == null) throw new ArgumentNullException(nameof(wrapper));
        return wrapper.Operator.Calculate(time, channel);
    }

    [Obsolete(ObsoleteMessage)]
    public static double Calculate(this SampleOperatorWrapper wrapper, double time, ChannelEnum channelEnum)
    {
        if (!Has(channelEnum)) throw new Exception($"{nameof(channelEnum)} not defined.");
        return Calculate(wrapper, time, channelEnum.Channel().Value);
    }
        
    [Obsolete(ObsoleteMessage)]
    public static double Calculate(this SampleOperatorWrapper wrapper, double time = 0, int channel = 0)
    {
        if (wrapper == null) throw new ArgumentNullException(nameof(wrapper));
        return wrapper.Result.Calculate(time, channel);
    }

    [Obsolete(ObsoleteMessage)]
    public static double Calculate(this CurveInWrapper wrapper, double time, ChannelEnum channelEnum)
    {
        if (!Has(channelEnum)) throw new Exception($"{nameof(channelEnum)} not defined.");
        return Calculate(wrapper, time, channelEnum.Channel().Value);
    }
        
    [Obsolete(ObsoleteMessage)]
    public static double Calculate(this CurveInWrapper wrapper, double time = 0, int channel = 0)
    {
        if (wrapper == null) throw new ArgumentNullException(nameof(wrapper));
        return wrapper.Result.Calculate(time, channel);
    }
}

// WrapperWishes From EnumWishes

[Obsolete(ObsoleteMessage)]
public static class EnumWrapperExtensions
{
    // SampleOperatorWrapper.AudioFileFormat

    [Obsolete(ObsoleteMessage)]
    public static AudioFileFormat GetAudioFormatEnumEntity(this SampleOperatorWrapper wrapper) 
        => wrapper.NotNull().Sample.NotNull().AudioFileFormat;

    [Obsolete(ObsoleteMessage)]
    public static AudioFileFormatEnum GetAudioFormat(this SampleOperatorWrapper wrapper) 
        => wrapper.NotNull().Sample.NotNull().GetAudioFileFormatEnum();

    [Obsolete(ObsoleteMessage)]
    public static void SetAudioFormatEnumEntity(this SampleOperatorWrapper wrapper, AudioFileFormat enumEntity) 
        => wrapper.NotNull().Sample.NotNull().AudioFileFormat = enumEntity;

    [Obsolete(ObsoleteMessage)]
    public static void SetAudioFormat(
        this SampleOperatorWrapper wrapper, AudioFileFormatEnum enumValue, IAudioFileFormatRepository repository)
        => wrapper.NotNull().Sample.NotNull().SetAudioFileFormatEnum(enumValue, repository);

    [Obsolete(ObsoleteMessage)]
    public static void SetAudioFormat(
        this SampleOperatorWrapper wrapper, AudioFileFormatEnum enumValue, IContext context = null)
        => wrapper.NotNull().Sample.NotNull().AudioFormat(enumValue, context);

    // SampleOperatorWrapper.InterpolationType

    [Obsolete(ObsoleteMessage)]
    public static InterpolationType GetInterpolationEnumEntity(this SampleOperatorWrapper wrapper) 
        => wrapper.NotNull().Sample.NotNull().InterpolationType;

    [Obsolete(ObsoleteMessage)]
    public static InterpolationTypeEnum GetInterpolation(this SampleOperatorWrapper wrapper) 
        => wrapper.NotNull().Sample.NotNull().GetInterpolationTypeEnum();

    [Obsolete(ObsoleteMessage)]
    public static void SetInterpolationEnumEntity(this SampleOperatorWrapper wrapper, InterpolationType enumEntity) 
        => wrapper.NotNull().Sample.NotNull().InterpolationType = enumEntity;

    [Obsolete(ObsoleteMessage)]
    public static void SetInterpolation(
        this SampleOperatorWrapper wrapper, InterpolationTypeEnum enumValue, IInterpolationTypeRepository repository)
        => wrapper.NotNull().Sample.NotNull().SetInterpolationTypeEnum(enumValue, repository);

    [Obsolete(ObsoleteMessage)]
    public static void SetInterpolation(
        this SampleOperatorWrapper wrapper, InterpolationTypeEnum enumValue, IContext context = null)
        => wrapper.NotNull().Sample.NotNull().SetInterpolationTypeEnum(enumValue, context);

    // SampleOperatorWrapper.SampleDataType

    [Obsolete(ObsoleteMessage)]
    public static SampleDataType GetSampleDataTypeEnumEntity(this SampleOperatorWrapper wrapper) 
        => wrapper.NotNull().Sample.NotNull().SampleDataType;

    [Obsolete(ObsoleteMessage)]
    public static SampleDataTypeEnum GetSampleDataTypeEnum(this SampleOperatorWrapper wrapper) 
        => wrapper.NotNull().Sample.NotNull().GetSampleDataTypeEnum();

    [Obsolete(ObsoleteMessage)]
    public static void SetSampleDataTypeEnumEntity(this SampleOperatorWrapper wrapper, SampleDataType enumEntity) 
        => wrapper.NotNull().Sample.NotNull().SampleDataType = enumEntity;

    [Obsolete(ObsoleteMessage)]
    public static void SetSampleDataTypeEnum(
        this SampleOperatorWrapper wrapper, SampleDataTypeEnum enumValue, ISampleDataTypeRepository repository)
        => wrapper.NotNull().Sample.NotNull().SetSampleDataTypeEnum(enumValue, repository);

    [Obsolete(ObsoleteMessage)]
    public static void SetSampleDataTypeEnum(
        this SampleOperatorWrapper wrapper, SampleDataTypeEnum enumValue, IContext context = null)
        => wrapper.NotNull().Sample.NotNull().SetSampleDataTypeEnum(enumValue, context);

    // SampleOperatorWrapper.SpeakerSetup

    [Obsolete(ObsoleteMessage)]
    public static SpeakerSetup GetSpeakerSetupEnumEntity(this SampleOperatorWrapper wrapper) 
        => wrapper.NotNull().Sample.NotNull().SpeakerSetup;

    [Obsolete(ObsoleteMessage)]
    public static SpeakerSetupEnum GetSpeakerSetup(this SampleOperatorWrapper wrapper) 
        => wrapper.NotNull().Sample.NotNull().GetSpeakerSetupEnum();

    [Obsolete(ObsoleteMessage)]
    public static void SetSpeakerSetupEnumEntity(this SampleOperatorWrapper wrapper, SpeakerSetup enumEntity) 
        => wrapper.NotNull().Sample.NotNull().SpeakerSetup = enumEntity;

    [Obsolete(ObsoleteMessage)]
    public static void SetSpeakerSetup(
        this SampleOperatorWrapper wrapper, SpeakerSetupEnum enumValue, ISpeakerSetupRepository repository)
        => wrapper.NotNull().Sample.NotNull().SetSpeakerSetupEnum(enumValue, repository);

    [Obsolete(ObsoleteMessage)]
    public static void SetSpeakerSetup(
        this SampleOperatorWrapper wrapper, SpeakerSetupEnum enumValue, IContext context = null)
        => wrapper.NotNull().Sample.NotNull().SetSpeakerSetupEnum(enumValue, context);

    // CurveInWrapper.NodeType

    [Obsolete(ObsoleteMessage)]
    public static NodeType TryGetNodeTypeEnumEntity(this CurveInWrapper wrapper) 
        => wrapper.NotNull().Curve.NotNull().TryGetNodeTypeEnumEntity();

    [Obsolete(ObsoleteMessage)]
    public static NodeTypeEnum TryGetNodeType(this CurveInWrapper wrapper)
    {
        ThrowIfNull(wrapper);
        return EnumExtensionWishes.TryGetNodeType(wrapper.Curve);
    }

    [Obsolete(ObsoleteMessage)]
    public static void SetNodeTypeEnumEntity(this CurveInWrapper wrapper, NodeType nodeType) 
        => wrapper.NotNull().Curve.NotNull().SetNodeTypeEnumEntity(nodeType);

    [Obsolete(ObsoleteMessage)]
    public static void SetNodeType(
        this CurveInWrapper wrapper, NodeTypeEnum nodeTypeEnum, IContext context = null)
    {
        ThrowIfNull(wrapper);
        EnumExtensionWishes.SetNodeType(wrapper.Curve, nodeTypeEnum, context);
    }
}

// WrapperWishes From NameWishes

[Obsolete(ObsoleteMessage)]
public static class NameWrapperExtension
{
    /// <inheritdoc cref="_names"/>
    [Obsolete(ObsoleteMessage)]
    public static CurveInWrapper SetName(this CurveInWrapper wrapper, string name)
    {
        if (wrapper == null) throw new ArgumentNullException(nameof(wrapper));
        if (wrapper.Operator() == null) throw new ArgumentNullException("wrapper.Operator()");

        wrapper.Operator().SetName(name);
        wrapper.Curve.SetName(name);

        return wrapper;
    }

    /// <inheritdoc cref="_names"/>
    [Obsolete(ObsoleteMessage)]
    public static SampleOperatorWrapper SetName(this SampleOperatorWrapper wrapper, string name)
    {
        if (wrapper == null) throw new ArgumentNullException(nameof(wrapper));
        if (wrapper.Operator() == null) throw new ArgumentNullException("wrapper.Operator()");

        wrapper.Operator().SetName(name);
        wrapper.Sample.SetName(name);

        return wrapper;
    }

    /// <inheritdoc cref="_names"/>
    [Obsolete(ObsoleteMessage)]
    public static OperatorWrapperBase SetName(this OperatorWrapperBase wrapper, string name)
    {
        if (wrapper == null) throw new ArgumentNullException(nameof(wrapper));
        wrapper.Operator.SetName(name);
        return wrapper;
    }
}

// WrapperWishes From UnderlyingWishes

[Obsolete(ObsoleteMessage)]
public static class UnderlyingWrapperExtensions
{
    /// <inheritdoc cref="_underlyingextensions"/>
    [Obsolete(ObsoleteMessage)]
    public static Operator Operator(this SampleOperatorWrapper wrapper) 
        => wrapper.NotNull().Result.NotNull().Operator;

    /// <inheritdoc cref="_underlyingextensions"/>
    [Obsolete(ObsoleteMessage)]
    public static Operator Operator(this CurveInWrapper wrapper) 
        => wrapper.NotNull().Result.NotNull().Operator;

    /// <inheritdoc cref="_getcurvewrapper"/>
    [Obsolete(ObsoleteMessage)]
    public static CurveInWrapper GetCurveWrapper(this Inlet entity) 
        => GetCurveWrapper(entity.NotNull().Input);

    /// <inheritdoc cref="_getcurvewrapper"/>
    [Obsolete(ObsoleteMessage)]
    public static CurveInWrapper GetCurveWrapper(this Outlet entity) 
        => GetCurveWrapper(entity.NotNull().Operator);

    /// <inheritdoc cref="_getcurvewrapper"/>
    [Obsolete(ObsoleteMessage)]
    public static CurveInWrapper GetCurveWrapper(this Operator entity) 
        => new (entity.NotNull().AsCurveIn);

    /// <inheritdoc cref="_getsamplewrapper" />
    [Obsolete(ObsoleteMessage)]
    public static SampleOperatorWrapper GetSampleWrapper(this Inlet entity) 
        => GetSampleWrapper(entity.NotNull().Input);

    /// <inheritdoc cref="_getsamplewrapper" />
    [Obsolete(ObsoleteMessage)]
    public static SampleOperatorWrapper GetSampleWrapper(this Outlet entity) 
        => GetSampleWrapper(entity.NotNull().Operator);

    /// <inheritdoc cref="_getsamplewrapper" />
    [Obsolete(ObsoleteMessage)]
    public static SampleOperatorWrapper GetSampleWrapper(this Operator entity) 
        => new (entity.NotNull().AsSampleOperator);
}

// WrapperWishes From StringifyWishes

[Obsolete(ObsoleteMessage)]
public static class StringifyWrapperExtensions
{
    /// <inheritdoc cref="_stringify"/>
    [Obsolete(ObsoleteMessage)]
    public static string Stringify(this OperatorWrapperBase wrapper, bool singleLine = false, bool canOmitNameForBasicMath = false)
    {
        ThrowIfNull(wrapper);
        return new Stringifier(singleLine, canOmitNameForBasicMath).StringifyRecursive(wrapper.Operator);
    }

    /// <inheritdoc cref="_stringify"/>
    [Obsolete(ObsoleteMessage)]
    public static string Stringify(this SampleOperatorWrapper wrapper, bool singleLine = false, bool canOmitNameForBasicMath = false)
    {
        ThrowIfNull(wrapper);
        return new Stringifier(singleLine, canOmitNameForBasicMath).StringifyRecursive(wrapper.Result);
    }

    /// <inheritdoc cref="_stringify"/>
    [Obsolete(ObsoleteMessage)]
    public static string Stringify(this CurveInWrapper wrapper, bool singleLine = false, bool canOmitNameForBasicMath = false)
    {
        ThrowIfNull(wrapper);
        return new Stringifier(singleLine, canOmitNameForBasicMath).StringifyRecursive(wrapper.Result);
    }
}

// WrapperWishes From ValidationWishes

[Obsolete(ObsoleteMessage)]
public static class ValidationWrapperExtension
{
    [Obsolete(ObsoleteMessage)]
    public static Result Validate(this OperatorWrapperBase wrapper, bool recursive = true)
    {
        ThrowIfNull(wrapper);
        return wrapper.Operator.Validate(recursive);
    }

    [Obsolete(ObsoleteMessage)]
    public static Result Validate(this CurveInWrapper wrapper, bool recursive = true)
    {
        ThrowIfNull(wrapper);
        return wrapper.Result.Validate(recursive);
    }

    [Obsolete(ObsoleteMessage)]
    public static Result Validate(this SampleOperatorWrapper wrapper, bool recursive = true)
    {
        ThrowIfNull(wrapper);
        return wrapper.Result.Validate(recursive);
    }

    [Obsolete(ObsoleteMessage)]
    public static void Assert(this OperatorWrapperBase wrapper, bool recursive = true)
    {
        ThrowIfNull(wrapper);
        wrapper.Operator.Assert(recursive);
    }

    [Obsolete(ObsoleteMessage)]
    public static void Assert(this CurveInWrapper wrapper, bool recursive = true)
    {
        ThrowIfNull(wrapper);
        wrapper.Result.Assert(recursive);
    }

    [Obsolete(ObsoleteMessage)]
    public static void Assert(this SampleOperatorWrapper wrapper, bool recursive = true)
    {
        ThrowIfNull(wrapper);
        wrapper.Result.Assert(recursive);
    }

    [Obsolete(ObsoleteMessage)]
    public static IList<string> GetWarnings(this OperatorWrapperBase wrapper, bool recursive = true)
    {
        ThrowIfNull(wrapper);
        return wrapper.Operator.GetWarnings(recursive);
    }

    [Obsolete(ObsoleteMessage)]
    public static IList<string> GetWarnings(this CurveInWrapper wrapper, bool recursive = true)
    {
        ThrowIfNull(wrapper);
        return wrapper.Result.GetWarnings(recursive);
    }

    [Obsolete(ObsoleteMessage)]
    public static IList<string> GetWarnings(this SampleOperatorWrapper wrapper, bool recursive = true)
    {
        ThrowIfNull(wrapper);
        return wrapper.Result.GetWarnings(recursive);
    }
}

// From WavWishes

[Obsolete(ObsoleteMessage)]
public static class WavHeaderWrapperExtensions
{
    [Obsolete(ObsoleteMessage)]
    public static WavHeaderStruct GetWavHeader(this SampleOperatorWrapper wrapper)
    {
        ThrowIfNull(wrapper);
        return wrapper.GetInfo().ToWavHeader();
    }

    [Obsolete(ObsoleteMessage)]
    public static AudioInfoWish GetInfo(this SampleOperatorWrapper wrapper)
    {
        ThrowIfNull(wrapper);
        return wrapper.Sample.ToInfo();
    }
}