using Newtonsoft.Json.Linq;

namespace NoSillyReborn.Configuration;

internal static class LegacyConfig
{
	private const int CurrentVersion = 2;

	private static readonly Job[] FirstJobs = [Job.AST, Job.BRD, Job.BLM, Job.DNC, Job.DRG, Job.MCH, Job.RDM, Job.SAM, Job.SMN, Job.WHM];

	public static JObject Convert(JObject root)
	{
		if (root["Version"] is { Type: JTokenType.Integer } version && version.Value<long>() >= CurrentVersion)
		{
			return root;
		}

		var converted = new JObject();
		if (root["IsEnabled"] is { Type: JTokenType.Boolean } enabled)
		{
			converted[nameof(Configs.Enabled)] = enabled;
		}

		if (root["EnabledJobs"] is not JArray { Count: > 0 } enabledJobs)
		{
			return converted;
		}

		var kept = new HashSet<long>();
		foreach (var token in enabledJobs)
		{
			if (token.Type == JTokenType.Integer)
			{
				_ = kept.Add(token.Value<long>());
			}
		}

		var disabled = new JArray();
		foreach (var job in FirstJobs)
		{
			if (!kept.Contains((long)job))
			{
				disabled.Add((int)job);
			}
		}

		converted[nameof(Configs.DisabledJobs)] = disabled;
		return converted;
	}
}
