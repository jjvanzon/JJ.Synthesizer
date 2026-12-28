// ReSharper disable UnusedMember.Global
// ReSharper disable PropertyCanBeMadeInitOnly.Global

namespace JJ.Business.Synthesizer.Tests.Accessors;

internal class ConfigSectionAccessor : AccessorCore
{
    public ConfigSectionAccessor() : base("JJ.Business.Synthesizer.Wishes.Config.ConfigSection") { }
    public ConfigSectionAccessor(object obj) : base(obj) { }
    
    public override bool Equals(object? obj)
    {
        if (obj == null) return Obj == null;
        if (obj is ConfigSectionAccessor other) return Obj == other.Obj;
        return obj == this;
    }
    
    // Primary Audio Properties
    
    public int? Bits            { get => Get<int?>(); set => Set(value); }
    public int? Channels        { get => Get<int?>(); set => Set(value); }
    public int? SamplingRate    { get => Get<int?>(); set => Set(value); }
    public int? CourtesyFrames  { get => Get<int?>(); set => Set(value); }
    public AudioFileFormatEnum?   AudioFormat   { get => Get<AudioFileFormatEnum?>(); set => Set(value); }
    public InterpolationTypeEnum? Interpolation { get => Get<InterpolationTypeEnum?>(); set => Set(value); }
    
    // Durations
    
    /// <inheritdoc cref="_notelength" />
    public double? NoteLength      { get => Get<double?>(); set => Set(value); }
    public double? BarLength       { get => Get<double?>(); set => Set(value); }
    public double? BeatLength      { get => Get<double?>(); set => Set(value); }
    public double? AudioLength     { get => Get<double?>(); set => Set(value); }
    public double? LeadingSilence  { get => Get<double?>(); set => Set(value); }
    public double? TrailingSilence { get => Get<double?>(); set => Set(value); }
    
    // Feature Toggles
    
    public bool? AudioPlayback      { get => Get<bool?>(); set => Set(value); }
    public bool? DiskCache          { get => Get<bool?>(); set => Set(value); }
    public bool? MathBoost          { get => Get<bool?>(); set => Set(value); }
    public bool? ParallelProcessing { get => Get<bool?>(); set => Set(value); }
    public bool? PlayAllTapes       { get => Get<bool?>(); set => Set(value); }
            
    // Tooling

    public ConfigToolingElementAccessor AzurePipelines { get => new(Get()!); set => Set(value.Obj); }
    public ConfigToolingElementAccessor NCrunch        { get => new(Get()!); set => Set(value.Obj); }
    
    // Misc
    
    public int?    FileExtensionMaxLength { get => Get<int?>(); set => Set(value); }
    /// <inheritdoc cref="_leafchecktimeout" />
    public double? LeafCheckTimeOut       { get => Get<double?>(); set => Set(value); }
    /// <inheritdoc cref="_leafchecktimeout" />
    public TimeOutActionEnum? TimeOutAction { get => Get<TimeOutActionEnum?>(); set => Set(value); }
}
