namespace NoSillyReborn.UI;

internal sealed partial class MainWindow
{
	private static readonly M3Segment[] FeedbackSegments =
	[
		new("Off", FontAwesomeIcon.BellSlash, "No notice"),
		new("Toast", FontAwesomeIcon.CommentAlt, "A short notice on screen"),
		new("Chat", FontAwesomeIcon.Comments, "A line in your chat log"),
	];

	private static readonly ConfigSetting<bool> EnabledSetting = ConfigSchema.Get<bool>(nameof(Configs.Enabled));
	private static readonly ConfigSetting<bool> HoldToCastSetting = ConfigSchema.Get<bool>(nameof(Configs.HoldToCast));
	private static readonly ConfigSetting<FeedbackMode> BlockFeedbackSetting = ConfigSchema.Get<FeedbackMode>(nameof(Configs.BlockFeedback));
	private static readonly ConfigSetting<FeedbackMode> ReplaceFeedbackSetting = ConfigSchema.Get<FeedbackMode>(nameof(Configs.ReplaceFeedback));

	private static readonly ConfigSetting[] RuleSettings =
	[
		ConfigSchema.Get<SortedSet<Job>>(nameof(Configs.DisabledJobs)),
		ConfigSchema.Get<SortedSet<Job>>(nameof(Configs.DisabledEvolvedJobs)),
		ConfigSchema.Get<Dictionary<string, bool>>(nameof(Configs.RuleOverrides)),
		ConfigSchema.Get<Dictionary<string, bool>>(nameof(Configs.EvolvedRuleOverrides)),
	];

	private static readonly M3SettingsPage BehaviorPage = new(BehaviorPageId, "Behavior", FontAwesomeIcon.SlidersH,
		"When No Silly Reborn steps in and how it tells you",
		new M3SettingsGroup("when", "When to step in", FontAwesomeIcon.ShieldAlt, null,
			SettingRows.Entry(EnabledSetting, static () => DrawEnabledRow()),
			SettingRows.SwitchEntry(nameof(Configs.OnlyInCombat)),
			SettingRows.SwitchEntry(nameof(Configs.InterceptMacros))),
		new M3SettingsGroup("hold", "Press and hold casting", FontAwesomeIcon.Repeat, null,
			SettingRows.Entry(HoldToCastSetting, DrawHoldToCastRow),
			SettingRows.SwitchEntry(nameof(Configs.HoldToCastAbilities)),
			SettingRows.SliderEntry(nameof(Configs.HoldToCastDelay))),
		new M3SettingsGroup("feedback", "Telling you about it", FontAwesomeIcon.Bell, null,
			SettingRows.Entry(BlockFeedbackSetting, static () => DrawFeedbackRow(BlockFeedbackSetting, true)),
			SettingRows.Entry(ReplaceFeedbackSetting, static () => DrawFeedbackRow(ReplaceFeedbackSetting, false)),
			SettingRows.SliderEntry(nameof(Configs.FeedbackCooldown))),
		new M3SettingsGroup("activity", "Activity log", FontAwesomeIcon.History, null,
			SettingRows.IntSliderEntry(nameof(Configs.HistorySize))),
		new M3SettingsGroup("reset", "Reset", FontAwesomeIcon.Undo, null,
			new M3SettingsEntry("Reset every rule", DrawResetRulesRow)));

	private static void DrawEnabledRow(string? description = null)
	{
		if (SettingRows.Switch(EnabledSetting, description: description))
		{
			ShowEnabled(Service.Config.Enabled);
		}
	}

	private static void DrawHoldToCastRow()
	{
		if (SettingRows.Switch(HoldToCastSetting))
		{
			ShowHoldToCast(Service.Config.HoldToCast);
		}
	}

	private static void DrawFeedbackRow(ConfigSetting<FeedbackMode> setting, bool blocked)
	{
		if (SettingRows.Segmented(setting, FeedbackSegments))
		{
			InterceptFeedback.Preview(blocked, setting.Get(Service.Config));
		}
	}

	private static void DrawResetRulesRow()
	{
		if (M3Widgets.RowHoldButton("Reset every rule###reset_rules", "Hold to reset",
			"Turns every job back on and puts each rule back to its default.", 1f, M3ButtonStyle.Danger, FontAwesomeIcon.Undo))
		{
			SettingRows.ResetWithUndo(RuleSettings, "Every rule is back to its default.");
		}
	}
}
