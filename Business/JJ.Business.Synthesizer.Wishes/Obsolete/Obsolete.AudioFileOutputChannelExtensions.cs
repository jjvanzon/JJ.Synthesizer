namespace JJ.Business.Synthesizer.Wishes.Obsolete;

using static AudioFileOutputChannelUseDiscouragedMessages;

internal static class AudioFileOutputChannelUseDiscouragedMessages
{
    public const string DiscouragedMessage = "Use AudioFileOutputChannel.AudioFileOutput instead.";
}

[Obsolete(DiscouragedMessage)]
public static class Obsolete_AudioFileExtensionWishes
{
    [Obsolete(DiscouragedMessage)]
    public static int SizeOfSampleDataType(this AudioFileOutputChannel entity) 
        => entity.NotNull().AudioFileOutput.NotNull().SizeOfBitDepth();

    [Obsolete(DiscouragedMessage)]
    public static int GetBits(this AudioFileOutputChannel entity)
        => entity.NotNull().AudioFileOutput.NotNull().Bits();

    [Obsolete(DiscouragedMessage)]
    public static int GetFrameSize(this AudioFileOutputChannel entity) 
        => entity.NotNull().AudioFileOutput.NotNull().FrameSize();

    /// <inheritdoc cref="_fileextension" />
    [Obsolete(DiscouragedMessage)]
    public static string GetFileExtension(this AudioFileOutputChannel entity) 
        => entity.NotNull().AudioFileOutput.NotNull().FileExtension();

    [Obsolete(DiscouragedMessage)]
    public static double GetNominalMax(this AudioFileOutputChannel entity) 
        => entity.NotNull().AudioFileOutput.NotNull().MaxAmplitude();

    /// <inheritdoc cref="_headerlength" />
    [Obsolete(DiscouragedMessage)]
    public static int GetHeaderLength(this AudioFileOutputChannel entity) 
        => entity.NotNull().AudioFileOutput.NotNull().HeaderLength();
}

/// <inheritdoc cref="_alternativeentrypointenumextensionwishes" />
[Obsolete(DiscouragedMessage)]
public static class Obsolete_AlternativeEntryPointEnumExtensionWishes
{
    // AudioFileOutputChannel AudioFormat

    [Obsolete(DiscouragedMessage)]
    public static AudioFileFormatEnum GetAudioFormat(this AudioFileOutputChannel entity)
        => entity.NotNull().AudioFileOutput.NotNull().GetAudioFileFormatEnum();

    [Obsolete(DiscouragedMessage)]
    public static void SetAudioFormat(
        this AudioFileOutputChannel entity, AudioFileFormatEnum enumValue, IAudioFileFormatRepository repository)
        => entity.NotNull().AudioFileOutput.NotNull().SetAudioFileFormatEnum(enumValue, repository);

    [Obsolete(DiscouragedMessage)]
    public static void SetAudioFormat(
        this AudioFileOutputChannel entity, AudioFileFormatEnum enumValue, IContext context)
        => entity.NotNull().AudioFileOutput.NotNull().AudioFormat(enumValue, context);

    [Obsolete(DiscouragedMessage)]
    public static AudioFileFormat GetAudioFileFormatEnumEntity(this AudioFileOutputChannel entity) 
        => entity.NotNull().AudioFileOutput.NotNull().AudioFileFormat;

    [Obsolete(DiscouragedMessage)]
    public static void SetAudioFileFormatEnumEntity(this AudioFileOutputChannel entity, AudioFileFormat enumEntity) 
        => entity.NotNull().AudioFileOutput.NotNull().AudioFileFormat = enumEntity;

    // AudioFileOutputChannel SampleDataTypeEnum

    [Obsolete(DiscouragedMessage)]
    public static SampleDataTypeEnum GetSampleDataTypeEnum(this AudioFileOutputChannel entity) 
        => entity.NotNull().AudioFileOutput.NotNull().GetSampleDataTypeEnum();

    [Obsolete(DiscouragedMessage)]
    public static void SetSampleDataTypeEnum(
        this AudioFileOutputChannel entity, SampleDataTypeEnum enumValue, ISampleDataTypeRepository repository)
        => entity.NotNull().AudioFileOutput.NotNull().SetSampleDataTypeEnum(enumValue, repository);

    [Obsolete(DiscouragedMessage)]
    public static void SetSampleDataTypeEnum(
        this AudioFileOutputChannel entity, SampleDataTypeEnum enumValue, IContext? context = null)
        => entity.NotNull().AudioFileOutput.NotNull().SetSampleDataTypeEnum(enumValue, context);

    [Obsolete(DiscouragedMessage)]
    public static SampleDataType GetSampleDataTypeEnumEntity(this AudioFileOutputChannel entity) 
        => entity.NotNull().AudioFileOutput.NotNull().SampleDataType;

    [Obsolete(DiscouragedMessage)]
    public static void SetSampleDataTypeEnumEntity(this AudioFileOutputChannel entity, SampleDataType enumEntity) 
        => entity.NotNull().AudioFileOutput.NotNull().SampleDataType = enumEntity;
}
    
[Obsolete(DiscouragedMessage)]
public static class Obsolete_AudioFileOutputChannel_WavHeaderExtensionWishes
{
    [Obsolete(DiscouragedMessage)]
    public static WavHeaderStruct GetWavHeader(this AudioFileOutputChannel entity) 
        => entity.NotNull().AudioFileOutput.NotNull().ToInfo().ToWavHeader();

    [Obsolete(DiscouragedMessage)]
    public static AudioInfoWish GetInfo(this AudioFileOutputChannel entity)
    {
        var info = entity.NotNull().AudioFileOutput.NotNull().ToInfo();
        info.Channels = 1;
        return info;
    }
}