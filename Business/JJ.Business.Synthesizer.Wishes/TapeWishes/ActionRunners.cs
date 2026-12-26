namespace JJ.Business.Synthesizer.Wishes.TapeWishes;

internal class VersatileActionRunner
{
    private readonly ActionRunner _actionRunner = new();
            
    // Run in Stages of Processing
        
    public void RunBeforeRecord(Tape tape)
    {
        ThrowIfNull(tape);
        _actionRunner.InterceptIfNeeded(tape.Actions.BeforeRecordChannel);
        _actionRunner.InterceptIfNeeded(tape.Actions.BeforeRecord);
    }
        
    public void RunAfterRecord(Tape tape)
    {
        ThrowIfNull(tape);
        _actionRunner.InterceptIfNeeded(tape.Actions.AfterRecordChannel);
        _actionRunner.InterceptIfNeeded(tape.Actions.AfterRecord);
    }
        
    public void RunForPostProcessing(IList<Tape> normalTapes, IList<Tape> stereoTapes)
    {
        // Mono and channel-specific intercepts are run per tape instead.
        _actionRunner.RunAfterRecordIfNeeded(stereoTapes);
            
        _actionRunner.SaveIfNeeded(normalTapes);
        _actionRunner.SaveIfNeeded(stereoTapes);
            
        _actionRunner.PlayIfNeeded(normalTapes);
        _actionRunner.PlayIfNeeded(stereoTapes);
    }
}
    
internal class ActionRunner
{
    // Actions Per Item

    public void InterceptIfNeeded(TapeAction action)
    {
        ThrowIfNull(action);
        if (!action.Active) return;
        action.Done = true;
        action.Intercept();
    }
        
    public void SaveIfNeeded(TapeAction action)
    {
        ThrowIfNull(action);
        if (!action.Active) return;
        action.Done = true;
        action.Save();
    }

    public void PlayIfNeeded(TapeAction action)
    {
        ThrowIfNull(action);
        if (!action.Active) return;
        action.Done = true;
        action.Play();
    }

    // Run Lists per Action Type
        
    public void RunAfterRecordIfNeeded(IList<Tape> tapes)
    {
        ThrowIfNull(tapes);
        foreach (Tape tape in tapes)
        {
            InterceptIfNeeded(tape.Actions.AfterRecord);
            InterceptIfNeeded(tape.Actions.AfterRecordChannel);
        }
    }
        
    public void SaveIfNeeded(IList<Tape> tapes)
    {
        ThrowIfNull(tapes);
        foreach (Tape tape in tapes)
        {
            SaveIfNeeded(tape.Actions.Save);
            SaveIfNeeded(tape.Actions.SaveChannels);
            SaveIfNeeded(tape.Actions.DiskCache);
        }
    }
        
    public void PlayIfNeeded(IList<Tape> tapes)
    {
        ThrowIfNull(tapes);
        foreach (Tape tape in tapes)
        {
            PlayIfNeeded(tape.Actions.Play);
            PlayIfNeeded(tape.Actions.PlayChannels);
            PlayIfNeeded(tape.Actions.PlayAllTapes);
        }
    }
}