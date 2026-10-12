using System.Diagnostics;
using System.Runtime.InteropServices;
using Reloaded.Memory.SigScan.ReloadedII.Interfaces;
using Reloaded.Mod.Interfaces;
using p3ppc.speedToggle.Template;
using p3ppc.speedToggle.Configuration;

namespace p3ppc.speedToggle;

/// <summary>
/// Toggles a speed-up with a key through the engine's time scale, which multiplies the frame time the game advances by.
/// </summary>
public unsafe partial class Mod : ModBase // <= Do not Remove.
{
    private readonly ILogger _logger;
    private Config _configuration;
    private readonly IModConfig _modConfig;

    private float* _timeScale;
    private bool _fast;

    public Mod(ModContext context)
    {
        _logger = context.Logger;
        _configuration = context.Configuration;
        _modConfig = context.ModConfig;

        if (!context.ModLoader.GetController<IStartupScanner>().TryGetTarget(out var scanner))
        {
            Log("Unable to get the Reloaded SigScan controller");
            return;
        }
        var baseAddress = Process.GetCurrentProcess().MainModule!.BaseAddress;
        // End of frame (skeleton graphics): after clamping the frame time it multiplies it by the time scale unless the
        // scale is 0; movss xmm1, [rip + disp32] loads the scale.
        scanner.AddMainModuleScan("F3 0F 10 0D ?? ?? ?? ?? 0F 2E C8 F3 0F 11 15 ?? ?? ?? ?? 7A 02 74 0C F3 0F 59 CA", result =>
        {
            if (!result.Found)
            {
                Log("Unable to find the time scale, the speed cannot be toggled");
                return;
            }
            var address = baseAddress + result.Offset;
            _timeScale = (float*)(address + 8 + *(int*)(address + 4));
            new Thread(PollKey) { IsBackground = true, Name = "p3ppc.speedToggle" }.Start();
        });
    }

    // Edge-triggered so holding the key toggles once; ignored unless a window of this process is in the foreground.
    private void PollKey()
    {
        var pid = (uint)Environment.ProcessId;
        var wasDown = false;
        while (true)
        {
            Thread.Sleep(15);
            var down = (GetAsyncKeyState((int)_configuration.Key) & 0x8000) != 0;
            if (down && !wasDown && GetWindowThreadProcessId(GetForegroundWindow(), out var owner) != 0 && owner == pid)
            {
                _fast = !_fast;
                Apply();
                Log(_fast ? $"Speed x{_configuration.Multiplier}" : "Speed x1");
            }
            wasDown = down;
        }
    }

    // 0 makes the engine skip the multiplication.
    private void Apply() => *_timeScale = _fast ? (float)Math.Max(_configuration.Multiplier, 0) : 0;

    private void Log(string message) => _logger.WriteLine($"[{_modConfig.ModId}] {message}");

    [LibraryImport("user32.dll")]
    private static partial short GetAsyncKeyState(int key);

    [LibraryImport("user32.dll")]
    private static partial nint GetForegroundWindow();

    [LibraryImport("user32.dll")]
    private static partial uint GetWindowThreadProcessId(nint window, out uint processId);

    #region Standard Overrides
    public override void ConfigurationUpdated(Config configuration)
    {
        _configuration = configuration;
        if (_timeScale != null) Apply();
        Log("Config Updated: Applying");
    }
    #endregion

    #region For Exports, Serialization etc.
#pragma warning disable CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider declaring as nullable.
    public Mod() { }
#pragma warning restore CS8618
    #endregion
}
