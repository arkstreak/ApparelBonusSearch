# Apparel Bonus Search

Wanna know which hats improve social impact? Which armor slows you down? Search for `+social` or `-speed` to find apparel by the stats it changes while worn.

Stat matches appear alongside the usual name matches.

## Where it works

- **Apparel policies**
- **Storage filters**
- **Bill ingredient filters:** finds apparel the bill **uses**.
- **(Dubs Mint Menus) Add bill list:** finds recipes that **make** matching apparel.

Modded apparel and stats work automatically when the item uses RimWorld's `equippedStatOffsets`. Effects applied through custom code may be missing. Undiscovered items stay hidden in the built-in filters.


## Examples

| Type | What it finds | Vanilla examples |
| --- | --- | --- |
| `speed` | Apparel that raises or lowers any stat with "speed" in its name | Flak jacket, flak pants |
| `+social` | Apparel that increases social impact | Cowboy hat, bowler hat |
| `-speed` | Apparel that lowers a speed stat | Plate armor, flak vest |
| `-psychic` | Apparel that lowers a psychic stat | Psychic foil helmet |
| `+` | Apparel that raises at least one stat | War mask, cowboy hat |
| `-` | Apparel that lowers at least one stat | Flak vest, psychic foil helmet |

Use part of a stat's name as it appears in your game language. Capitalization doesn't matter. Without a sign, type at least two characters to search stats.

## Installation
Harmony is the only requirement. Can be safely added or removed mid-game.

### Steam Installation
1. Subscribe to [Harmony](https://steamcommunity.com/sharedfiles/filedetails/?id=2009463077)
2. Subscribe to [Apparel Bonus Search](https://steamcommunity.com/sharedfiles/filedetails/?id=3865610368) on Steam Workshop
3. Enable `Apparel Bonus Search` in the Mods menu, after Harmony and any UI mods listed under Compatibility


### Non-Steam Installation
1. Make sure you have [Harmony](https://github.com/pardeike/HarmonyRimWorld) installed
2. [Download the latest release](https://github.com/arkstreak/ApparelBonusSearch/releases/latest) and unzip it into your `RimWorld\Mods` folder
3. Enable `Apparel Bonus Search` in the Mods menu, after Harmony and any UI mods listed under Compatibility


## Compatibility

Built-in support for:

- [UI Rethemed - Core](https://steamcommunity.com/sharedfiles/filedetails/?id=3832843406) and [Assign](https://steamcommunity.com/sharedfiles/filedetails/?id=3852278467)
- [Dubs Mint Menus](https://steamcommunity.com/sharedfiles/filedetails/?id=1446523594)

Other UI mods should work if they use the vanilla filter search, e.g. RimHUD, Vanilla UI+ and SimplyUI.


## Performance

It runs when a supported menu checks a search result. It adds no simulation tick updates.

In a game with 567 mods on RimWorld 1.7, a local benchmark showed that the mod added about **0.05 ms** to a new `+social` search across all 30,005 thing definitions, including 780 apparel.