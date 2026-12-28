namespace JJ.Business.Synthesizer.Wishes;

// Save in SynthWishes

public partial class SynthWishes
{
    // SynthWishes Statics (Buff-to-Buff) (End-of-Chain)
        
    public static TapeAction Save(
        TapeAction action, 
        string filePath = "", [CallerMemberName] string callerMemberName = "")
    {
        ThrowIfNull(action);
        action.Log();
        InternalSave(action.Tape.Buff, action.GetFilePath(filePath, callerMemberName), callerMemberName);
        return action;
    }

    public static Tape Save(
        Tape tape, 
        string filePath = "", [CallerMemberName] string callerMemberName = "")
    {
        ThrowIfNull(tape);
        tape.LogAction(ActionEnum.Save);
        string filePathResolved = tape.GetFilePath(filePath, callerMemberName);
        InternalSave(tape.Buff, filePathResolved, callerMemberName);
        return tape;
    }
        
    public static Buff Save(
        Buff buff,
        string filePath = "", [CallerMemberName] string callerMemberName = "")
    {
        ThrowIfNull(buff);
        buff.LogAction(ActionEnum.Save);
        string filePathResolved = ResolveFilePath(buff.AudioFormat(), filePath, callerMemberName); // Resolve to use AudioFormat
        buff.FilePath = InternalSave(buff, filePathResolved, callerMemberName);
        return buff;
    }

    public static Buff Save(
        AudioFileOutput audioFileOutput,
        string filePath = "", [CallerMemberName] string callerMemberName = "")
    {
        ThrowIfNull(audioFileOutput);
            
        audioFileOutput.LogAction(ActionEnum.Save);
            
        if (Exists(audioFileOutput.FilePath))
        {
            return new Buff
            {
                FilePath = audioFileOutput.FilePath = InternalSave(audioFileOutput.FilePath, filePath, callerMemberName),
                UnderlyingAudioFileOutput = audioFileOutput
            };
        }
        else
        {
            return MakeBuffLegacy(
                audioFileOutput,
                inMemory: false, ConfigResolver.Static.GetCourtesyFrames, 
                audioFileOutput.Name, filePath, callerMemberName);
        }
    }

    public static string Save(
        Sample sample, 
        string filePath = "", [CallerMemberName] string callerMemberName = "")
    {
        ThrowIfNull(sample);
        sample.LogAction(ActionEnum.Save);
        string resolvedFilePath = ResolveFilePath(sample.AudioFormat(), filePath, ResolveName(sample, callerMemberName));
        return sample.Location = InternalSave(sample.Bytes, resolvedFilePath, callerMemberName);
    }
        
    public static string Save(
        byte[] bytes, 
        string filePath = "", [CallerMemberName] string callerMemberName = "")
    {
        ThrowIfNull(bytes);
        bytes.LogAction(ActionEnum.Save);
        return InternalSave(bytes, filePath, callerMemberName);
    }
        
    public static string Save(
        string sourceFilePath, 
        string destFilePath = "", [CallerMemberName] string callerMemberName = "")
    {
        destFilePath.LogFileAction(sourceFilePath);
        return InternalSave(sourceFilePath, destFilePath, callerMemberName);
    }
        
    private static string InternalSave(Buff buff, string destFilePath, string callerMemberName)
    {
        if (FilledIn(buff.Bytes))
        {
            return InternalSave(buff.Bytes, destFilePath, callerMemberName);
        }
            
        if (Exists(buff.FilePath))
        {
            return InternalSave(buff.FilePath, destFilePath, callerMemberName);
        }
             
        throw new Exception("No audio recorded. You could call Record(tape), " +
                            "but this really shouldn't happen if you use the Run command.");
    }
        
    private static string InternalSave(byte[] bytes, string destFilePath, string callerMemberName)
    {
        string resolvedDestFilePath = ResolveFilePath("", destFilePath, callerMemberName);
            
        (string numberedDestFilePath, FileStream fileStream) 
            = CreateSafeFileStream(resolvedDestFilePath, maxExtensionLength: ConfigResolver.Static.GetFileExtensionMaxLength);
            
        using (fileStream)
        {
            fileStream.Write(bytes, 0, bytes.Length);
        }

        numberedDestFilePath.LogFileAction();
            
        return numberedDestFilePath;
    }

    private static string InternalSave(string sourceFilePath, string destFilePath, string callerMemberName)
    {
        string resolvedDestFilePath = ResolveFilePath("", destFilePath, sourceFilePath, callerMemberName);
        (string numberedDestFilePath, FileStream destStream) 
            = CreateSafeFileStream(resolvedDestFilePath, maxExtensionLength: ConfigResolver.Static.GetFileExtensionMaxLength);
            
        using (var sourceStream = new FileStream(sourceFilePath, FileMode.Open, FileAccess.Read, FileShare.Read))
        using (destStream)
        {
            sourceStream.CopyTo(destStream);
        }
            
        numberedDestFilePath.LogFileAction(numberedDestFilePath, sourceFilePath);
            
        return numberedDestFilePath;
    }
        
    // SynthWishes Instance Save (Mid-Chain)
        
    /// <inheritdoc cref="_makebuff" />
    public FlowNode Save(
        FlowNode signal, 
        string filePath = "", [CallerMemberName] string callerMemberName = "")
        => Save(signal, null, filePath, callerMemberName);
        
    /// <inheritdoc cref="_makebuff" />
    public FlowNode Save(
        FlowNode signal, FlowNode? duration, 
        string filePath = "", [CallerMemberName] string callerMemberName = "")
    {
        _tapes.Upsert(ActionEnum.Save, signal, duration, "", filePath, null, callerMemberName);
        return signal;
    }
        
    // SynthWishes Instance SaveChannels (Mid-Chain)
        
    /// <inheritdoc cref="_makebuff" />
    public FlowNode SaveChannels(
        FlowNode signal, 
        string filePath = "", [CallerMemberName] string callerMemberName = "")
        => SaveChannels(signal, null, filePath, callerMemberName);
        
    /// <inheritdoc cref="_makebuff" />
    public FlowNode SaveChannels(
        FlowNode signal, FlowNode? duration = null, 
        string filePath = "", [CallerMemberName] string callerMemberName = "")
    {
        _tapes.Upsert(ActionEnum.SaveChannels, signal, duration, "", filePath, null, callerMemberName);
        return signal;
    }
}

public partial class FlowNode
{
    // FlowNode Save (Mid-Chain)
        
    /// <inheritdoc cref="_makebuff" />
    public FlowNode Save(
        string filePath = "", [CallerMemberName] string callerMemberName = "")
        => _synthWishes.Save(this, filePath, callerMemberName);
        
    /// <inheritdoc cref="_makebuff" />
    public FlowNode Save(
        FlowNode duration,
        string filePath = "", [CallerMemberName] string callerMemberName = "")
        => _synthWishes.Save(this, duration, filePath, callerMemberName);

    // FlowNode SaveChannels (Mid-Chain)
        
    /// <inheritdoc cref="_makebuff" />
    public FlowNode SaveChannels(
        string filePath = "", [CallerMemberName] string callerMemberName = "")
        => _synthWishes.SaveChannels(this, filePath, callerMemberName);
        
    /// <inheritdoc cref="_makebuff" />
    public FlowNode SaveChannels(
        FlowNode duration, 
        string filePath = "", [CallerMemberName] string callerMemberName = "")
        => _synthWishes.SaveChannels(this, duration, filePath, callerMemberName);

    // FlowNode Save (Buff-to-Buff) (End-of-Chain)

    public FlowNode Save(
        Tape tape, 
        string filePath = "", [CallerMemberName] string callerMemberName = "")
    { SynthWishes.Save(tape, filePath, callerMemberName); return this; }

    public FlowNode Save(
        Buff buff, 
        string filePath = "", [CallerMemberName] string callerMemberName = "")
    { SynthWishes.Save(buff, filePath, callerMemberName); return this; }
        
    public FlowNode Save(
        AudioFileOutput audioFileOutput, 
        string filePath = "", [CallerMemberName] string callerMemberName = "") 
    { SynthWishes.Save(audioFileOutput, filePath, callerMemberName); return this; }

    public FlowNode Save(
        Sample sample, 
        string filePath = "", [CallerMemberName] string callerMemberName = "") 
    { SynthWishes.Save(sample, filePath, callerMemberName); return this; }
        
    public FlowNode Save(
        byte[] bytes, 
        string filePath = "", [CallerMemberName] string callerMemberName = "") 
    { SynthWishes.Save(bytes, filePath, callerMemberName); return this; }
}

// Save Extensions (Buff-to-Buff) (End-of-Chain)

public static class SaveExtensionWishes 
{
    // Object Targeting (Buff-to-Buff) (End-of-Chain)
        
    public static TapeAction Save(
        this TapeAction tapeAction,
        string filePath = "", [CallerMemberName] string callerMemberName = "") 
        => SynthWishes.Save(tapeAction, filePath, callerMemberName);

    public static Tape Save(
        this Tape tape,
        string filePath = "", [CallerMemberName] string callerMemberName = "") 
        => SynthWishes.Save(tape, filePath, callerMemberName);
        
    public static Buff Save(
        this Buff buff,
        string filePath = "", [CallerMemberName] string callerMemberName = "") 
        => SynthWishes.Save(buff, filePath, callerMemberName);
        
    public static Buff Save(
        this AudioFileOutput audioFileOutput,
        string filePath = "", [CallerMemberName] string callerMemberName = "") 
        => SynthWishes.Save(audioFileOutput, filePath, callerMemberName);
        
    public static void Save(
        this Sample sample, 
        string filePath = "", [CallerMemberName] string callerMemberName = "") 
        => SynthWishes.Save(sample, filePath, callerMemberName);

    public static void Save(
        this byte[] bytes, 
        string filePath = "", [CallerMemberName] string callerMemberName = "") 
        => SynthWishes.Save(bytes, filePath, callerMemberName);
    
    // Statics Turned Instance (Buff-to-Buff) (End-of-Chain)
        
    public static SynthWishes Save(
        this SynthWishes synthWishes, 
        Tape tape, 
        string filePath = "", [CallerMemberName] string callerMemberName = "") 
    {
        SynthWishes.Save(tape, filePath, callerMemberName);
        return synthWishes.NotNull();
    }

    public static SynthWishes Save(
        this SynthWishes synthWishes, 
        Buff buff, 
        string filePath = "", [CallerMemberName] string callerMemberName = "") 
    {
        SynthWishes.Save(buff, filePath, callerMemberName);
        return synthWishes.NotNull();
    }
        
    public static SynthWishes Save(
        this SynthWishes synthWishes, 
        AudioFileOutput audioFileOutput, 
        string filePath = "", [CallerMemberName] string callerMemberName = "") 
    {
        SynthWishes.Save(audioFileOutput, filePath, callerMemberName);
        return synthWishes.NotNull();
    }

    public static SynthWishes Save(
        this SynthWishes synthWishes, 
        Sample sample, 
        string filePath = "", [CallerMemberName] string callerMemberName = "") 
    {
        SynthWishes.Save(sample, filePath, callerMemberName);
        return synthWishes.NotNull();
    }
        
    public static SynthWishes Save(
        this SynthWishes synthWishes,
        byte[] bytes, 
        string filePath = "", [CallerMemberName] string callerMemberName = "") 
    {
        SynthWishes.Save(bytes, filePath, callerMemberName);
        return synthWishes.NotNull();
    }
}