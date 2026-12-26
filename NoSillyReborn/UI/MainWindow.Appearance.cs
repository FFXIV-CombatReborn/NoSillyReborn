namespace NoSillyReborn.UI;

internal sealed partial class MainWindow
{
	private static readonly M3SettingsPage AppearancePage = AppearanceSettings.CreatePage(AppearancePageId, "Lavender", Configs.DefaultAccent);

	private void DrawAppearancePage()
	{
		AppearancePage.Draw();
		_ = M3Appearance.WindowCard(this);
	}
}
