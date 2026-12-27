namespace JJ.Business.Synthesizer.Wishes.Obsolete;

using static AudioFileOutputChannel_ExtensionObsoleteMessages;

internal static class AudioFileOutputChannel_ExtensionObsoleteMessages
{
    public const string ObsoleteMessage = "Use AudioFileOutputChannel.AudioFileOutput instead.";
}

[Obsolete(ObsoleteMessage)]
public static class Obsolete_AudioFileExtensionWishes
{
    [Obsolete(ObsoleteMessage)]
    public static int SizeOfSampleDataType(this AudioFileOutputChannel entity) 
        => entity.NotNull().AudioFileOutput.NotNull().SizeOfBitDepth();

    [Obsolete(ObsoleteMessage)]
    public static int GetBits(this AudioFileOutputChannel entity)
        => entity.NotNull().AudioFileOutput.NotNull().Bits();

    [Obsolete(ObsoleteMessage)]
    public static int GetFrameSize(this AudioFileOutputChannel entity) 
        => entity.NotNull().AudioFileOutput.NotNull().FrameSize();

    /// <inheritdoc cref="_fileextension" />
    [Obsolete(ObsoleteMessage)]
    public static string GetFileExtension(this AudioFileOutputChannel entity) 
        => entity.NotNull().AudioFileOutput.NotNull().FileExtension();

    [Obsolete(ObsoleteMessage)]
    public static double GetNominalMax(this AudioFileOutputChannel entity) 
        => entity.NotNull().AudioFileOutput.NotNull().MaxAmplitude();

    /// <inheritdoc cref="_headerlength" />
    [Obsolete(ObsoleteMessage)]
    public static int GetHeaderLength(this AudioFileOutputChannel entity) 
        => entity.NotNull().AudioFileOutput.NotNull().HeaderLength();
}

/// <inheritdoc cref="_alternativeentrypointenumextensionwishes" />
[Obsolete(ObsoleteMessage)]
public static class Obsolete_AlternativeEntryPointEnumExtensionWishes
{
    // AudioFileOutputChannel AudioFormat

    [Obsolete(ObsoleteMessage)]
    public static AudioFileFormatEnum GetAudioFormat(this AudioFileOutputChannel entity)
        => entity.NotNull().AudioFileOutput.NotNull().GetAudioFileFormatEnum();

    [Obsolete(ObsoleteMessage)]
    public static void SetAudioFormat(
        this AudioFileOutputChannel entity, AudioFileFormatEnum enumValue, IAudioFileFormatRepository repository)
        => entity.NotNull().AudioFileOutput.NotNull().SetAudioFileFormatEnum(enumValue, repository);

    [Obsolete(ObsoleteMessage)]
    public static void SetAudioFormat(
        this AudioFileOutputChannel entity, AudioFileFormatEnum enumValue, IContext context = null)
        => entity.NotNull().AudioFileOutput.NotNull().AudioFormat(enumValue, context);

    [Obsolete(ObsoleteMessage)]
    public static AudioFileFormat GetAudioFileFormatEnumEntity(this AudioFileOutputChannel entity) 
        => entity.NotNull().AudioFileOutput.NotNull().AudioFileFormat;

    [Obsolete(ObsoleteMessage)]
    public static void SetAudioFileFormatEnumEntity(this AudioFileOutputChannel entity, AudioFileFormat enumEntity) 
        => entity.NotNull().AudioFileOutput.NotNull().AudioFileFormat = enumEntity;

    // AudioFileOutputChannel SampleDataTypeEnum

    [Obsolete(ObsoleteMessage)]
    public static SampleDataTypeEnum GetSampleDataTypeEnum(this AudioFileOutputChannel entity) 
        => entity.NotNull().AudioFileOutput.NotNull().GetSampleDataTypeEnum();

    [Obsolete(ObsoleteMessage)]
    public static void SetSampleDataTypeEnum(
        this AudioFileOutputChannel entity, SampleDataTypeEnum enumValue, ISampleDataTypeRepository repository)
        => entity.NotNull().AudioFileOutput.NotNull().SetSampleDataTypeEnum(enumValue, repository);

    [Obsolete(ObsoleteMessage)]
    public static void SetSampleDataTypeEnum(
        this AudioFileOutputChannel entity, SampleDataTypeEnum enumValue, IContext context = null)
        => entity.NotNull().AudioFileOutput.NotNull().SetSampleDataTypeEnum(enumValue, context);

    [Obsolete(ObsoleteMessage)]
    public static SampleDataType GetSampleDataTypeEnumEntity(this AudioFileOutputChannel entity) 
        => entity.NotNull().AudioFileOutput.NotNull().SampleDataType;

    [Obsolete(ObsoleteMessage)]
    public static void SetSampleDataTypeEnumEntity(this AudioFileOutputChannel entity, SampleDataType enumEntity) 
        => entity.NotNull().AudioFileOutput.NotNull().SampleDataType = enumEntity;
}
    
[Obsolete(ObsoleteMessage)]
public static class Obsolete_AudioFileOutputChannel_WavHeaderExtensionWishes
{
    [Obsolete(ObsoleteMessage)]
    public static WavHeaderStruct GetWavHeader(this AudioFileOutputChannel entity) 
        => entity.NotNull().AudioFileOutput.NotNull().ToInfo().ToWavHeader();

    [Obsolete(ObsoleteMessage)]
    public static AudioInfoWish GetInfo(this AudioFileOutputChannel entity)
    {
        var info = entity.NotNull().AudioFileOutput.NotNull().ToInfo();
        info.Channels = 1;
        return info;
    }
}