namespace JJ.Business.Synthesizer.Wishes.Helpers;

internal class AudioFileOutputCalculatorAccessor
{
    private readonly AccessorCore _accessor;
        
    public AudioFileOutputCalculatorAccessor(IAudioFileOutputCalculator obj)
    {
        // TODO: AccessorCore constructor might not require this explicit reflection.
        Assembly assembly = typeof(IAudioFileOutputCalculator).Assembly;
        const string typeName = "JJ.Business.Synthesizer.Calculation.AudioFileOutputs.AudioFileOutputCalculatorBase";
        Type type = assembly.GetType(typeName, true).NotNull();
        _accessor = new AccessorCore(obj, type);
    }

    public Stream? _stream
    {
        get => _accessor.Get<Stream>();
        set => _accessor.Set(value);
    }
}