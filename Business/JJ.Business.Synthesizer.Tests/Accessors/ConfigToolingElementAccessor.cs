// ReSharper disable UnusedMember.Global
namespace JJ.Business.Synthesizer.Tests.Accessors;

internal class ConfigToolingElementAccessor : AccessorCore
{
    public ConfigToolingElementAccessor() : base("ConfigToolingElement") { }
    public ConfigToolingElementAccessor(object obj) : base(obj) { }
    
    public bool? AudioPlayback           { get => Get<bool?>(); set => Set(value); }
    public int?  SamplingRate            { get => Get<int? >(); set => Set(value); }
    public bool? ImpersonationMode       { get => Get<bool?>(); set => Set(value); }
}