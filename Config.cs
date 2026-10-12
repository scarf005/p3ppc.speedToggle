using System.ComponentModel;
using p3ppc.speedToggle.Template.Configuration;

namespace p3ppc.speedToggle.Configuration;

public class Config : Configurable<Config>
{
    [DisplayName("Speed Multiplier")]
    [Description("How many times faster the game runs while the speed-up is on.")]
    [DefaultValue(3.0)]
    public double Multiplier { get; set; } = 3.0;

    [DisplayName("Toggle Key")]
    [Description("Turns the speed-up on and off while the game window is focused.")]
    [DefaultValue(ToggleKey.F1)]
    public ToggleKey Key { get; set; } = ToggleKey.F1;
}

// Windows virtual-key codes.
public enum ToggleKey
{
    F1 = 0x70, F2, F3, F4, F5, F6, F7, F8, F9, F10, F11, F12,
}

/// <summary>
/// Allows you to override certain aspects of the configuration creation process (e.g. create multiple configurations).
/// Override elements in <see cref="ConfiguratorMixinBase"/> for finer control.
/// </summary>
public class ConfiguratorMixin : ConfiguratorMixinBase
{
}
