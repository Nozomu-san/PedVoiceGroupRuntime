using CommunityScriptHookVDotNetCore.Source;
using StandardGameOperations.Source;

namespace PedVoiceGroupRuntime.Source;

public sealed class PedVoiceGroupRuntimeScript : Script4
{
    private const string AudioFlag = "LoadMPData";
    private IScriptAudioFlags? _flags;

    protected override Task OnStartAsync(
        ScriptStartContext context)
    {
        _flags = context.Services.GetRequired<IScriptAudioFlags>();
        _flags.Retain(AudioFlag);
        return Task.CompletedTask;
    }

    protected override Task OnStopAsync(ScriptStopContext context)
    {
        if (context.Reason is ScriptStopReason.SourceRemoved)
        {
            _flags?.Release(AudioFlag);
        }

        return Task.CompletedTask;
    }
}