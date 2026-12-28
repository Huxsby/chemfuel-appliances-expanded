# Chemfuel Appliances Expanded (Continued)

![A colony at night](docs/steam/gallery/02-colony.jpg)

Chemfuel-powered appliances for RimWorld: workbenches, stoves, smelters, a crematorium, heaters, coolers, lights, sun lamps, braziers, turbines and a chemfuel deep drill, with extra content for Vanilla Expanded mods.

On the Steam Workshop: [Chemfuel Appliances Expanded (Continued)](https://steamcommunity.com/sharedfiles/filedetails/?id=3838917129).

A continuation of [Appliances Expanded](https://steamcommunity.com/sharedfiles/filedetails/?id=2869098359) by Scorpio, for RimWorld **1.6 and 1.7** (tested on 1.7). The 1.3 to 1.5 folders are kept as the original left them and declared so the Workshop accepts the upload, but they are neither updated nor tested. Package ID: `huxsby.chemfuelappliances`.

## Credits

Original mod: [Appliances Expanded](https://steamcommunity.com/sharedfiles/filedetails/?id=2869098359) by Scorpio ([original repository](https://github.com/Scorpiopt/Appliances-Expanded-)).

- **Scorpio**: direction and XML
- **Taranchuk**: C#
- **Sir Van**: art and infographics
- **Argon**: art and XML

The stew pot drawn on the chemfuel pot while a stew cooks (`Textures/Things/Buildings/ChemfuelPot/StewPotFull_*`) comes from [Vanilla Cooking Expanded - Stews](https://steamcommunity.com/sharedfiles/filedetails/?id=2134312965), by the Vanilla Expanded team (Oskar Potocki, Sarg Bjornson, Chowder), reduced to the pot alone.

Continued with the permission Scorpio gave to anyone who wishes to continue his mods, as long as the original and its contributors are credited. The history of this repository starts with Scorpio's own commits.

## Requirements

- [Harmony](https://steamcommunity.com/sharedfiles/filedetails/?id=2009463077)
- [Vanilla Expanded Framework](https://steamcommunity.com/sharedfiles/filedetails/?id=2023507013)

Optional content loads only with Royalty, Ideology, Vanilla Cooking Expanded, Vanilla Chemfuel Expanded, Vanilla Furniture Expanded - Power and Production, Vanilla Factions Expanded - Empire or Better Architect Menu (see `loadFolders.xml`). With Combat Extended, the chemfuel smithies get the recipes it adds to the vanilla smithy (`1.6/CombatExtended`). Other compatibility patches that other mods made for the original look for its package ID (`scpchemfuel.appliances`) and do not apply to this version yet.

## Moving from the original

Do not run this together with the original Appliances Expanded (`scpchemfuel.appliances`): both define the same buildings. Unsubscribe from the original first. The buildings keep their internal names, so they stay in your saves. This continuation removed two: a darklight sun lamp loads as a sun lamp, still dark, and a gas turbine as a chemfuel turbine.

## Layout

```
About/            name, package ID, credits, preview
Languages/        strings of the mod's own code
Patches/          patches shared by every game version
Textures/         art (Sir Van and Argon; the stew pot, Vanilla Expanded team)
1.3/ 1.4/ 1.5/    older game versions, kept as the original left them (declared, not maintained)
1.6/              the current content: Defs, patches, assemblies and C# source
  Source/         the main assembly (builds for 1.6 and, with -p:GameVersion=1.7, for 1.7)
  VChemE/Source/  the assembly used with Vanilla Chemfuel Expanded (needs VEF's PipeSystem)
1.7/              only what differs on 1.7: the assemblies built for .NET 10 and Harmony 3
docs/steam/       pictures of the Workshop page, which loads them from here
```

On 1.7 the game loads the 1.6 folders and then `1.7` on top, so a file in `1.7/` replaces the one with the same path in `1.6/`.

## Translations

Spanish (Spain and Latin America), French, Brazilian Portuguese, Italian, German, Polish, Russian, Simplified and Traditional Chinese, Japanese and Korean, in RimWorld's own format: `Languages/<language>/Keyed/` for the strings of the mod's code, and `DefInjected/` inside each load folder for its buildings and items (`1.6/Languages/`, `1.6/VCE/Languages/`...), so a conditional folder's translations load only with its mod. Each entry keeps the English it translates in an `<!-- EN: ... -->` comment. They are drafts, most of them machine translated, that use each language's own RimWorld terms; corrections by native speakers are welcome as issues or pull requests. Terms of mods that ship only in English (deepchem) are kept as those mods show them.

## Bug reports and pull requests

Bug reports are welcome on the Steam page or as issues here: please include your `Player.log` and mod list. Pull requests should change `1.6/` (and `1.7/` only for what must differ there); the older version folders are not edited. The C# is built with the .NET SDK against the `Krafs.Rimworld.Ref` NuGet packages; the game's own DLLs are never committed.

## License

The original mod has no license. This continuation does not add one to code and art it does not own; Scorpio's permission covers continuing and distributing the mod with the credits above.
