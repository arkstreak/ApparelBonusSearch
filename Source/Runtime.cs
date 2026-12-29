using System.Reflection;
using System.Runtime.CompilerServices;
using HarmonyLib;
using RimWorld;
using Verse;

[assembly: InternalsVisibleTo("Validation")]

namespace ApparelBonusSearch;

[StaticConstructorOnStartup]
public static class Initializer
{
	static Initializer() => Runtime.SetupGameFilters();
}

/// <summary>What a search text means for the stats that apparel changes while worn (ThingDef.equippedStatOffsets).</summary>
public static class BonusSearch
{
	// e.g. "social": any change to a stat with that text in its label. "+social": only raises it. "-social": only lowers it
	// a sign alone finds every piece that raises (or lowers) something. Without a sign, one letter would match nearly everything
	public static bool Matches(ThingDef? def, string? search)
	{
		if (def?.apparel == null || def.equippedStatOffsets.NullOrEmpty() || search.NullOrEmpty()) return false;
		string text = search!.Trim();
		int sign = text.StartsWith('+') ? 1 : text.StartsWith('-') ? -1 : 0;
		if (sign != 0)
		{
			text = text.Substring(1).TrimStart();
		}
		else if (text.Length < 2)
		{
			return false;
		}

		foreach (var offset in def.equippedStatOffsets)
		{
			// same cut-off as UI Rethemed's tooltip, so everything found also shows there
			if (offset?.stat?.label == null || Math.Abs(offset.value) < 0.0001f) continue;
			if (sign != 0 && Math.Sign(offset.value) != sign) continue;
			if (offset.stat.label.Contains(text, StringComparison.OrdinalIgnoreCase)) return true;
		}
		return false;
	}
}

// each filter list decides in one Matches(ThingDef) method whether a thing fits the search; a postfix adds the bonus matches
// guard, separate for each list: the exact method and the string field that holds the search text. Name matches are never removed
public static class Runtime
{
	public const string Owner = "arkstreak.apparelbonussearch";
	public const string Name = "[Apparel Bonus Search]";
	private static readonly Harmony harmony = new(Owner);
	
	public static void SetupGameFilters()
	{
		var lists = new List<string>();
		if (InstallVanilla()) lists.Add("game filters");
		if (InstallRethemed("lazyfridaystudio.uirethemed.assign", "UIRethemedAssign", "UIRethemed.Assign.FilterTree+Context")) lists.Add("UI Rethemed - Assign");
		if (InstallRethemed("lazyfridaystudio.uirethemed.core", "UIRethemedCore", "UIRethemed.Core.FilterTree+Context")) lists.Add("UI Rethemed - Core");
		if (InstallDubsMint("dubwise.dubsmintmenus", "DubsMintMenus", "DubsMintMenus.Patch_BillStack_DoListing")) lists.Add("Dubs Mint Menus");
		if (lists.Count == 0) return;
		var self = LoadedModManager.RunningModsListForReading.First(m => m.PackageId.Equals(Owner, StringComparison.OrdinalIgnoreCase));
		Log.Message($"{Name} search covers apparel bonuses in: {string.Join(", ", lists)}.");
	}

	internal static bool InstallVanilla() => Patch(typeof(QuickSearchFilter), "searchText", nameof(VanillaMatches), "the game's filters");

	private static bool InstallRethemed(string packageId, string assemblyName, string typeName)
	{
		var mod = LoadedModManager.RunningModsListForReading.FirstOrDefault(m => m.PackageId.Equals(packageId, StringComparison.OrdinalIgnoreCase));
		if (mod == null) return false;
		return InstallRethemed(mod.assemblies.loadedAssemblies.FirstOrDefault(a => a.GetName().Name == assemblyName), typeName);
	}

	internal static bool InstallRethemed(Assembly? assembly, string typeName) =>
		Patch(assembly?.GetType(typeName, false), "search", nameof(RethemedMatches), typeName);

	private static bool InstallDubsMint(string packageId, string assemblyName, string typeName)
	{
		var mod = LoadedModManager.RunningModsListForReading.FirstOrDefault(m => m.PackageId.Equals(packageId, StringComparison.OrdinalIgnoreCase));
		if (mod == null) return false;
		return InstallDubsMint(mod.assemblies.loadedAssemblies.FirstOrDefault(a => a.GetName().Name == assemblyName), typeName);
	}

	internal static bool InstallDubsMint(Assembly? assembly, string typeName) =>
		Patch(assembly?.GetType(typeName, false), "searchString", nameof(DubsMatches), typeName, "parc", typeof(RecipeDef), isStatic: true);

	private static bool Patch(Type? type, string field, string postfix, string what, string methodName = "Matches", Type? parameterType = null, bool isStatic = false)
	{
		try
		{
			var method = type == null ? null :
				AccessTools.DeclaredMethod(type, methodName,
					new[] { parameterType ?? typeof(ThingDef) });

			if (method == null || method.IsStatic != isStatic || method.ReturnType != typeof(bool) || AccessTools.DeclaredField(type, field)?.FieldType != typeof(string))
			{
				Log.Warning($"{Name} Target changed; requires review: the search of {what} was not found as expected. Bonuses are not searched there.");
				return false;
			}
			harmony.Patch(method, postfix: new HarmonyMethod(typeof(Runtime), postfix));
			return true;
		}
		catch (Exception e)
		{
			Log.Warning($"{Name} Target changed; requires review: could not extend the search of {what}: {e}");
			return false;
		}
	}

	// the game's method answers false for undiscovered things, those stay hidden
	public static void VanillaMatches(ThingDef td, string ___searchText, ref bool __result)
	{
		if (!__result && BonusSearch.Matches(td, ___searchText) && !Find.HiddenItemsManager.Hidden(td))
		{
			__result = true;
		}
	}

	// UI Rethemed leaves undiscovered things out before it asks
	public static void RethemedMatches(ThingDef def, string ___search, ref bool __result)
	{
		if (!__result)
		{
			__result = BonusSearch.Matches(def, ___search);
		}
	}

	// dubs searches recipes, not things, match the produced thing from the recipe
	public static void DubsMatches(RecipeDef p, string ___searchString, ref bool __result)
	{
		if (!__result)
		{
			__result = BonusSearch.Matches(p.ProducedThingDef, ___searchString);
		}
	}
}
