namespace JJ.Business.Synthesizer.Wishes
{
    using static StreamerObsoleteMessages;

    public partial class SynthWishes
    {
        public void Record(Tape tape)
        {
            if (tape == null) throw new ArgumentNullException(nameof(tape));
            if (tape.IsBuff) return;
            MakeBuff(tape);
            tape.LogAction("Update");
        }
        
        /// <inheritdoc cref="_makebuff" />
        [Obsolete(ObsoleteMessage)]
        public Buff Record(
            FlowNode signal, FlowNode duration,
            string name = null, [CallerMemberName] string callerMemberName = null)
            => MakeBuffLegacy(
                signal, duration,
                inMemory: true, mustPad: default, name, null, callerMemberName);

        /// <inheritdoc cref="_makebuff" />
        [Obsolete(ObsoleteMessage)]
        public Buff Record(
            IList<FlowNode> channelSignals, FlowNode duration = null,
            string name = null, [CallerMemberName] string callerMemberName = null) 
            => MakeBuffLegacy(
                channelSignals, duration, 
                inMemory: true, mustPad: default, name, null, callerMemberName);
    }
}