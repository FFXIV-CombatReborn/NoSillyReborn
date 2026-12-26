namespace NoSillyReborn.Configuration;

[ConfigNode("general")]
[ConfigNode("hold")]
[ConfigNode("feedback")]
[ConfigNode("rules")]
[ConfigNode("interface")]
internal sealed class Configs : IM3Settings
{
	public const int MinHistorySize = 10;
	public const int MaxHistorySize = 500;
	public const float MinHoldDelay = 0.1f;
	public const float MaxHoldDelay = 0.5f;

	public static readonly Vector4 DefaultAccent = M3ColorMath.FromRgb(0x847DA3);

	[Node("general")]
	[Setting("Guard my inputs", $"The master switch. {Service.AltCommand} toggle does the same.")]
	public bool Enabled { get; set; } = true;

	[Node("general")]
	[Setting("Only in combat", "Leaves your inputs alone while you're out of combat.")]
	public bool OnlyInCombat { get; set; }

	[Node("general")]
	[Setting("Check macros too", "Also checks actions used from macros, such as /ac lines.")]
	public bool InterceptMacros { get; set; } = true;

	[Node("hold")]
	[Setting("Hold a button to keep casting", $"Keeps casting while you hold a hotbar button down, instead of needing to mash it. {Service.AltCommand} hold does the same.")]
	public bool HoldToCast { get; set; }

	[Node("hold")]
	[DependsOn(nameof(HoldToCast))]
	[Setting("Repeat abilities too", "Also repeats off-GCD abilities while held. Leave this off to only fire an ability once per hold so charges aren't spent back-to-back.")]
	public bool HoldToCastAbilities { get; set; }

	[Node("hold")]
	[DependsOn(nameof(HoldToCast))]
	[SettingRange(MinHoldDelay, MaxHoldDelay, 0.05, Format = "%.2f s")]
	[Setting("Hold delay", "How long a button must be held before it starts repeating.")]
	public float HoldToCastDelay { get; set; } = 0.2f;

	[Node("feedback")]
	[Setting("When an input is blocked", "A blocked button does nothing, so a notice tells you why.", Keywords = "toast chat notice")]
	public FeedbackMode BlockFeedback { get; set; } = FeedbackMode.Toast;

	[Node("feedback")]
	[Setting("When an input is rerouted", "The action that fires shows on your hotbar anyway, so this starts off.", Keywords = "toast chat notice")]
	public FeedbackMode ReplaceFeedback { get; set; } = FeedbackMode.Off;

	[Node("feedback")]
	[SettingRange(0, 30, 0.5, SliderMax = 10, Format = "%.1f s")]
	[Setting("Quiet time between notices", "Mashing a blocked button only shows one notice per rule in this time.")]
	public float FeedbackCooldown { get; set; } = 2f;

	[Node("feedback")]
	[SettingRange(MinHistorySize, MaxHistorySize, 10)]
	[Setting("Intercepts to keep", "How many entries the activity log remembers this session.")]
	public int HistorySize { get; set; } = 100;

	[Node("rules")]
	public SortedSet<Job> DisabledJobs { get; set; } = [];

	[Node("rules")]
	public Dictionary<string, bool> RuleOverrides { get; set; } = [];

	[Node("rules")]
	public SortedSet<Job> DisabledEvolvedJobs { get; set; } = [];

	[Node("rules")]
	public Dictionary<string, bool> EvolvedRuleOverrides { get; set; } = [];

	[Node("interface")]
	[Setting("Accent color", "The whole color scheme is built from this one color. Pick a preset, or the last swatch for your own color.", Keywords = "theme colour")]
	public Vector4 UiAccentColor { get; set; } = DefaultAccent;

	[Node("interface")]
	[SettingRange(M3Appearance.MinTextScale, M3Appearance.MaxTextScale, 0.05, Format = "%.2fx")]
	[Setting("Text size", "Scales the text, on top of Dalamud's own font size.", Keywords = "font scale")]
	public float UiTextScale { get; set; } = 1f;

	[Node("interface")]
	[SettingRange(M3.MinTextContrast, M3.MaxTextContrast, 0.05, Format = "%.0f%%", DisplayFactor = 100f)]
	[Setting("Text contrast", "Brightens text and descriptions against the background. 0% is the standard look.")]
	public float UiTextContrast { get; set; }

	[Node("interface")]
	[SettingRange(M3Appearance.MinElementScale, M3Appearance.MaxElementScale, 0.05, Format = "%.2fx")]
	[Setting("Control size", "Scales buttons, switches, fields and the other controls.")]
	public float UiElementScale { get; set; } = 1f;

	[Node("interface")]
	[SettingRange(M3Appearance.MinPaddingScale, M3Appearance.MaxPaddingScale, 0.05, Format = "%.2fx")]
	[Setting("Spacing", "Scales the space around and between things, without resizing them.", Keywords = "padding")]
	public float UiPaddingScale { get; set; } = 1f;

	[Node("interface")]
	[SettingRange(M3Appearance.MinMotionScale, M3Appearance.MaxMotionScale, 0.05, Format = "%.0f%%", DisplayFactor = 100f)]
	[Setting("Animation length", "How long animations take, such as folding a window or opening a card. 0% turns them off.", Keywords = "motion")]
	public float UiMotionScale { get; set; } = 1f;

	[Node("interface")]
	[Setting("Compact layout", "Tighter padding and shorter rows, so more fits on screen.")]
	public bool UiCompactLayout { get; set; }

	[Node("interface")]
	[Setting("Inline descriptions", "Show each setting's description under its name. Turn it off to show descriptions on hover instead.")]
	public bool UiInlineDescriptions { get; set; } = true;

	[Node("interface")]
	[Setting("Icons-only sidebar", "Turn the sidebar into a narrow strip of icons. Hover an icon to see its name.")]
	public bool UiIconSidebar { get; set; }

	[Node("interface")]
	public Dictionary<string, float> WindowOpacities
	{
		get;
		set => field = M3WindowAppearanceStore.NormalizeOpacities(value);
	} = [];

	[Node("interface")]
	public Dictionary<string, float> WindowBlurs
	{
		get;
		set => field = M3WindowAppearanceStore.NormalizeBlurs(value);
	} = [];

	bool IM3Settings.UiDescriptionTooltips => !UiInlineDescriptions;

	public static void Save()
	{
		ConfigStore.Instance?.MarkChanged();
	}

	public SortedSet<Job> DisabledJobsFor(RotationType rotationType)
	{
		return rotationType == RotationType.Evolved ? DisabledEvolvedJobs : DisabledJobs;
	}

	public Dictionary<string, bool> RuleOverridesFor(RotationType rotationType)
	{
		return rotationType == RotationType.Evolved ? EvolvedRuleOverrides : RuleOverrides;
	}
}
