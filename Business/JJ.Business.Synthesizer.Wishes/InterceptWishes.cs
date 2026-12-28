// ReSharper disable ParameterHidesMember

namespace JJ.Business.Synthesizer.Wishes;

// Executing the Intercept Action

internal static class InterceptWishes
{
    internal static void Intercept(TapeAction action)
    {
        NotNull(action.Callback)(action.Tape);
        action.Log();
    }
}

internal static class InterceptExtensionWishes
{
    internal static void Intercept(this TapeAction action) => InterceptWishes.Intercept(action);
}
    
// Intercept in SynthWishes

public partial class SynthWishes
{
    // Instance BeforeRecord (Start-of-Chain)
        
    /// <inheritdoc cref="_makebuff" />
    public FlowNode BeforeRecord(
        FlowNode signal, 
        Action<Tape> callback, [CallerMemberName] string callerMemberName = "")
        => BeforeRecord(signal, null, "", callback, callerMemberName);
        
    /// <inheritdoc cref="_makebuff" />
    public FlowNode BeforeRecord(
        FlowNode signal, FlowNode? duration,
        Action<Tape> callback, [CallerMemberName] string callerMemberName = "")
        => BeforeRecord(signal, duration, "", callback, callerMemberName);

    /// <inheritdoc cref="_makebuff" />
    public FlowNode BeforeRecord(
        FlowNode signal, string name,
        Action<Tape> callback, [CallerMemberName] string callerMemberName = "")
        => BeforeRecord(signal, null, name, callback, callerMemberName);

    /// <inheritdoc cref="_makebuff" />
    public FlowNode BeforeRecord(
        FlowNode signal, FlowNode? duration, string name,
        Action<Tape> callback, [CallerMemberName] string callerMemberName = "")
    {
        _tapes.Upsert(ActionEnum.BeforeRecord, signal, duration, name, "", callback, callerMemberName);
        return signal;
    }

    // Instance AfterRecord (Start-of-Chain)
        
    /// <inheritdoc cref="_makebuff" />
    public FlowNode AfterRecord(
        FlowNode signal, 
        Action<Tape> callback, [CallerMemberName] string callerMemberName = "")
        => AfterRecord(signal, null, "", callback, callerMemberName);
        
    /// <inheritdoc cref="_makebuff" />
    public FlowNode AfterRecord(
        FlowNode signal, FlowNode? duration,
        Action<Tape> callback, [CallerMemberName] string callerMemberName = "")
        => AfterRecord(signal, duration, "", callback, callerMemberName);

    /// <inheritdoc cref="_makebuff" />
    public FlowNode AfterRecord(
        FlowNode signal, string name,
        Action<Tape> callback, [CallerMemberName] string callerMemberName = "")
        => AfterRecord(signal, null, name, callback, callerMemberName);

    /// <inheritdoc cref="_makebuff" />
    public FlowNode AfterRecord(
        FlowNode signal, FlowNode? duration, string name,
        Action<Tape> callback, [CallerMemberName] string callerMemberName = "")
    {
        _tapes.Upsert(ActionEnum.AfterRecord, signal, duration, name, "", callback, callerMemberName);
        return signal;
    }

    // Instance BeforeRecordChannel (Start-of-Chain)

    /// <inheritdoc cref="_makebuff" />
    public FlowNode BeforeRecordChannel(
        FlowNode signal,
        Action<Tape> callback, [CallerMemberName] string callerMemberName = "")
        => BeforeRecordChannel(signal, null, "", callback, callerMemberName);

    /// <inheritdoc cref="_makebuff" />
    public FlowNode BeforeRecordChannel(
        FlowNode signal, FlowNode? duration, 
        Action<Tape> callback, [CallerMemberName] string callerMemberName = "")
        => BeforeRecordChannel(signal, duration, "", callback, callerMemberName);
        
    /// <inheritdoc cref="_makebuff" />
    public FlowNode BeforeRecordChannel(
        FlowNode signal, string name, 
        Action<Tape> callback, [CallerMemberName] string callerMemberName = "")
        => BeforeRecordChannel(signal, null, name, callback, callerMemberName);

    /// <inheritdoc cref="_makebuff" />
    public FlowNode BeforeRecordChannel(
        FlowNode signal, FlowNode? duration, string name,
        Action<Tape> callback, [CallerMemberName] string callerMemberName = "")
    {
        _tapes.Upsert(ActionEnum.BeforeRecordChannel, signal, duration, name, "", callback, callerMemberName);
        return signal;
    }
        
    // Instance AfterRecordChannel (Start-of-Chain)

    /// <inheritdoc cref="_makebuff" />
    public FlowNode AfterRecordChannel(
        FlowNode signal,
        Action<Tape> callback, [CallerMemberName] string callerMemberName = "")
        => AfterRecordChannel(signal, null, "", callback, callerMemberName);

    /// <inheritdoc cref="_makebuff" />
    public FlowNode AfterRecordChannel(
        FlowNode signal, FlowNode? duration, 
        Action<Tape> callback, [CallerMemberName] string callerMemberName = "")
        => AfterRecordChannel(signal, duration, "", callback, callerMemberName);
        
    /// <inheritdoc cref="_makebuff" />
    public FlowNode AfterRecordChannel(
        FlowNode signal, string name, 
        Action<Tape> callback, [CallerMemberName] string callerMemberName = "")
        => AfterRecordChannel(signal, null, name, callback, callerMemberName);

    /// <inheritdoc cref="_makebuff" />
    public FlowNode AfterRecordChannel(
        FlowNode signal, FlowNode? duration, string name,
        Action<Tape> callback, [CallerMemberName] string callerMemberName = "")
    {
        _tapes.Upsert(ActionEnum.AfterRecordChannel, signal, duration, name, "", callback, callerMemberName);
        return signal;
    }
}
    
// Intercept in FlowNode

public partial class FlowNode
{
    // FlowNode BeforeRecord (Mid-Chain)
        
    /// <inheritdoc cref="_makebuff" />
    public FlowNode BeforeRecord(
        Action<Tape> callback, [CallerMemberName] string callerMemberName = "")
        => _synthWishes.BeforeRecord(this, null, "", callback, callerMemberName);
        
    /// <inheritdoc cref="_makebuff" />
    public FlowNode BeforeRecord(
        FlowNode duration,
        Action<Tape> callback, [CallerMemberName] string callerMemberName = "")
        => _synthWishes.BeforeRecord(this, duration, "", callback, callerMemberName);
        
    /// <inheritdoc cref="_makebuff" />
    public FlowNode BeforeRecord(
        string name,
        Action<Tape> callback, [CallerMemberName] string callerMemberName = "")
        => _synthWishes.BeforeRecord(this, null, name, callback, callerMemberName);

    /// <inheritdoc cref="_makebuff" />
    public FlowNode BeforeRecord(
        FlowNode duration, string name,
        Action<Tape> callback, [CallerMemberName] string callerMemberName = "")
        => _synthWishes.BeforeRecord(this, duration, name, callback, callerMemberName);
        
    // FlowNode AfterRecord (Mid-Chain)
        
    /// <inheritdoc cref="_makebuff" />
    public FlowNode AfterRecord(
        Action<Tape> callback, [CallerMemberName] string callerMemberName = "")
        => _synthWishes.AfterRecord(this, null, "", callback, callerMemberName);
        
    /// <inheritdoc cref="_makebuff" />
    public FlowNode AfterRecord(
        FlowNode duration,
        Action<Tape> callback, [CallerMemberName] string callerMemberName = "")
        => _synthWishes.AfterRecord(this, duration, "", callback, callerMemberName);
        
    /// <inheritdoc cref="_makebuff" />
    public FlowNode AfterRecord(
        string name,
        Action<Tape> callback, [CallerMemberName] string callerMemberName = "")
        => _synthWishes.AfterRecord(this, null, name, callback, callerMemberName);

    /// <inheritdoc cref="_makebuff" />
    public FlowNode AfterRecord(
        FlowNode duration, string name,
        Action<Tape> callback, [CallerMemberName] string callerMemberName = "")
        => _synthWishes.AfterRecord(this, duration, name, callback, callerMemberName);

    // FlowNode BeforeRecordChannel (Mid-Chain)
       
    /// <inheritdoc cref="_makebuff" />
    public FlowNode BeforeRecordChannel(
        Action<Tape> callback, [CallerMemberName] string callerMemberName = "")
        => _synthWishes.BeforeRecordChannel(this, null, "", callback, callerMemberName);
        
    /// <inheritdoc cref="_makebuff" />
    public FlowNode BeforeRecordChannel(
        FlowNode duration, 
        Action<Tape> callback, [CallerMemberName] string callerMemberName = "")
        => _synthWishes.BeforeRecordChannel(this, duration, "", callback, callerMemberName);
        
    /// <inheritdoc cref="_makebuff" />
    public FlowNode BeforeRecordChannel(
        string name, 
        Action<Tape> callback, [CallerMemberName] string callerMemberName = "")
        => _synthWishes.BeforeRecordChannel(this, null, name, callback, callerMemberName);

    /// <inheritdoc cref="_makebuff" />
    public FlowNode BeforeRecordChannel(
        FlowNode duration, string name,
        Action<Tape> callback, [CallerMemberName] string callerMemberName = "")
        => _synthWishes.BeforeRecordChannel(this, duration, name, callback, callerMemberName);
    
    // FlowNode AfterRecordChannel (Mid-Chain)
       
    /// <inheritdoc cref="_makebuff" />
    public FlowNode AfterRecordChannel(
        Action<Tape> callback, [CallerMemberName] string callerMemberName = "")
        => _synthWishes.AfterRecordChannel(this, null, "", callback, callerMemberName);
        
    /// <inheritdoc cref="_makebuff" />
    public FlowNode AfterRecordChannel(
        FlowNode duration, 
        Action<Tape> callback, [CallerMemberName] string callerMemberName = "")
        => _synthWishes.AfterRecordChannel(this, duration, "", callback, callerMemberName);
        
    /// <inheritdoc cref="_makebuff" />
    public FlowNode AfterRecordChannel(
        string name, 
        Action<Tape> callback, [CallerMemberName] string callerMemberName = "")
        => _synthWishes.AfterRecordChannel(this, null, name, callback, callerMemberName);

    /// <inheritdoc cref="_makebuff" />
    public FlowNode AfterRecordChannel(
        FlowNode duration, string name,
        Action<Tape> callback, [CallerMemberName] string callerMemberName = "")
        => _synthWishes.AfterRecordChannel(this, duration, name, callback, callerMemberName);
}