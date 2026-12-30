// ReSharper disable ConditionIsAlwaysTrueOrFalseAccordingToNullableAPIContract
#pragma warning disable IDE0028 // Use initializer

namespace JJ.Business.Synthesizer.Wishes.Helpers;

internal static class DebuggerDisplayFormatter
{
    public static string GetDebuggerDisplay(FlowNode obj)
    {
        ThrowIfNull(obj);
            
        var elements = new List<string>();

        if (!obj.IsConst)
        { 
            elements.Add($"{obj.Calculate()}");
            elements.Add("=");
        }

        elements.Add($"{obj}");
        elements.Add(FormatTypeName(obj));

        return Join(" ", elements);
    }

    public static string GetDebuggerDisplay(Tape obj)
    {
        ThrowIfNull(obj);
            
        string text = FormatTypeName(obj) + " ";
            
        text += $"{obj.Descriptor()} ";
            
        text += " | " + obj.GetSignals().Descriptor();
            
        return text;
    }
        
    public static string GetDebuggerDisplay(Buff buff)
    {
        ThrowIfNull(buff);
            
        string bytesDescriptor = "";
        if (Has(buff.Bytes))
        {
            bytesDescriptor = PrettyByteCount(buff.Bytes.Length);
        }

        string filePathDescriptor = "";
        if (Has(buff.FilePath) && Exists(buff.FilePath))
        {
            filePathDescriptor = buff.FilePath;
        }
            
        string[] elements = [ bytesDescriptor, buff.ConfigLog(), filePathDescriptor ];
        string formattedElements = Join(" | ", elements.Where(FilledIn));

        return FormatTypeName(buff) + " " + formattedElements;
    }
        
    public static string GetDebuggerDisplay(SynthWishes synthWishes)
    {
        ThrowIfNull(synthWishes);
        string typeString = FormatTypeName(synthWishes) + " ";
        string tapesString = synthWishes.TapeCount + " Tapes | ";
        string configString = synthWishes.ConfigLog(title: "", sep: " | ");
        string debuggerDisplay = typeString + tapesString + configString;
        return debuggerDisplay;
    }

    public static string GetDebuggerDisplay(ConfigResolver configResolver) => FormatTypeName(configResolver) + " " + configResolver.ConfigLog();
    
    public static string GetDebuggerDisplay(ConfigSection configSection) => FormatTypeName(configSection) + " " + configSection.ConfigLog();

    public static string GetDebuggerDisplay(AudioInfoWish audioInfoWish) => FormatTypeName(audioInfoWish) + " " + audioInfoWish.ConfigLog();
        
    public static string GetDebuggerDisplay(TapeAction action)
    {
        ThrowIfNull(action);
            
        var elements = new List<string>();
            
        // Type
        elements.Add("{Action}");
            
        // State
           
        string activeGlyph = "";
        if (action.Active) activeGlyph = ">";
            
        if      (!action.On && !action.Done) elements.Add(activeGlyph + "(Off)");
        else if (!action.On &&  action.Done) elements.Add(activeGlyph + "(Off but Done)");
        else if ( action.On && !action.Done) elements.Add(activeGlyph + "(On)");
        else if ( action.On &&  action.Done) elements.Add(activeGlyph + "(Done)");
        
        // Name
        elements.Add(action.Type.ToString());
            
        // Callback
        if (action.Callback != null) elements.Add("with Callback");
            
        // Parent
        if ((action.On || action.Done) && action.Tape != null)
        {
            elements.Add("- " + action.Tape.GetName());
        }
            
        return Join(" ", elements);
    }
        
    internal static string GetDebuggerDisplay(TapeActions actions)
    {
        ThrowIfNull(actions);
        string descriptor = actions.Descriptor();
        if (Has(descriptor)) return "{Actions:" + actions.Descriptor() + "}";
        return "{Actions:none}";
    }

    internal static string GetDebuggerDisplay(TapeConfig tapeConfig)
    {
        ThrowIfNull(tapeConfig);
        return FormatTypeName(tapeConfig) + " " + tapeConfig.ConfigLog();
    }

    private static string FormatTypeName(object obj)
    {
        ThrowIfNull(obj);
        return $"{{{obj.GetType().Name}}}";
    }
}