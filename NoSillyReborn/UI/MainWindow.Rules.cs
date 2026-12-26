namespace NoSillyReborn.UI;

internal sealed partial class MainWindow
{
	private static readonly M3SettingsPage[] SettingsPages = [BehaviorPage, AppearancePage];

	private readonly List<GuardRule> _searchResults = [];
	private readonly List<M3SettingsSearchResult> _settingsResults = [];

	protected override bool SupportsSearch => true;

	protected override string SearchHint => "Search rules and settings";

	private static void DrawRolePage(JobRole role, RotationType rotationType)
	{
		foreach (var set in RuleBook.AllFor(rotationType))
		{
			if (set.Role != role)
			{
				continue;
			}

			using (M3Card.Begin($"rules_{rotationType}_{set.Job}"))
			{
				DrawJobHeader(set, set.Job, null);
				DrawRuleList(set);
			}
		}
	}

	protected override void OnSearchChanged(string text)
	{
		_searchResults.Clear();
		var query = text.Trim();
		M3SettingsSearch.Find(SettingsPages, query, _settingsResults);
		if (query.Length == 0)
		{
			return;
		}

		AddSearchResults(RuleBook.Reborn, query);
		AddSearchResults(RuleBook.Evolved, query);
	}

	protected override string SearchSubtitle(string text)
	{
		var rules = Plural(_searchResults.Count, "matching rule", "matching rules");
		return _settingsResults.Count == 0 ? rules : $"{rules} · {Plural(_settingsResults.Count, "settings group", "settings groups")}";
	}

	protected override void DrawSearchResults(string text)
	{
		if (_searchResults.Count == 0 && _settingsResults.Count == 0)
		{
			_ = M3Widgets.EmptyState("##search_empty", "Nothing found",
				$"Nothing matches \"{text.Trim()}\". Try a job, an action, a setting or a shorter word.", FontAwesomeIcon.Search);
			return;
		}

		var accent = 0;
		DrawSearchGroup(RuleBook.Reborn, ref accent);
		DrawSearchGroup(RuleBook.Evolved, ref accent);
		if (_settingsResults.Count > 0 && M3SettingsSearch.Draw(_settingsResults, text) is { } page)
		{
			_ = ShowPage(page.Id);
		}
	}

	private void AddSearchResults(JobRules[] sets, string query)
	{
		foreach (var set in sets)
		{
			foreach (var rule in set.Rules)
			{
				if (rule.MatchesSearch(query))
				{
					_searchResults.Add(rule);
				}
			}
		}
	}

	private void DrawSearchGroup(JobRules[] sets, ref int accent)
	{
		foreach (var set in sets)
		{
			if (!HasResultFor(set))
			{
				continue;
			}

			var title = set.RotationType == RotationType.Evolved ? $"{set.Job.GetName()} (Evolved)" : set.Job.GetName();
			using (M3Card.Begin($"search_{set.RotationType}_{set.Job}", title, FontAwesomeIcon.None, M3.AccentFor(accent++), M3CardStyle.Outlined))
			{
				foreach (var rule in _searchResults)
				{
					if (rule.Job == set.Job && rule.RotationType == set.RotationType)
					{
						DrawRuleRow(rule, set.IsEnabled);
					}
				}

				if (M3SettingRow.NavigationRow($"##search_open_{set.RotationType}_{set.Job}", $"Every {RoleName(set.Role)} rule", null,
					FontAwesomeIcon.ListUl, FontAwesomeIcon.ChevronRight, M3.Scheme.Tertiary))
				{
					_ = ShowPage(RolePageId(set.Role, set.RotationType));
				}
			}
		}
	}

	private bool HasResultFor(JobRules set)
	{
		foreach (var rule in _searchResults)
		{
			if (rule.Job == set.Job && rule.RotationType == set.RotationType)
			{
				return true;
			}
		}

		return false;
	}
}
