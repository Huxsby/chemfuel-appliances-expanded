# Changelog

Release notes of Chemfuel Appliances Expanded (Continued), newest first.

## 1.0.5

1.0.5 - The chemfuel wall light hangs on the wall like the base game's wall lamp.

### Fixes
- Chemfuel wall light: it now hangs like the base game's wall lamp, on the floor tile in front of the wall and facing it, instead of sitting inside the wall. Building it no longer destroys a pipe or conduit running under the wall, and a wall can hold a light on each side. Thanks to Friday 13 for the report.
- With Vanilla Chemfuel Expanded: the wall light still refills from a chemfuel pipe on its tile, but it is no longer part of the pipe itself. Building it keeps that pipe, and no pipe end shows on the floor under the light.
- Existing saves: wall lights already built are moved in front of their wall when the game loads, keeping their fuel, colour and on/off switch. A light with no free tile in front is uninstalled next to the wall, ready to be placed again, and a message says so.

### Tested
- On RimWorld 1.7 (build 5036) and 1.6 (build 4871): every appliance with every Vanilla Expanded add-on this mod supports, the wall light's drawings next to the base game's wall lamp, and a save from version 1.0.4 with wall lights over piped walls.

## 1.0.4

1.0.4 - Stews in the chemfuel pot, and chemfuel pot fixes.

### New
- Vanilla Cooking Expanded - Stews: the chemfuel pot also cooks its simple, fine and lavish stews. They need Stew cooking as well as the pot's Soup cooking; until then they do not show in the pot's menu.
- While a stew cooks, the chemfuel pot shows Stews' own stew pot on top; soups keep the pot's own lid. The stew pot's art is the Vanilla Expanded team's.

### Fixes
- Chemfuel pot: its bills no longer get stuck on the first one. If the first bill's ingredient is not on the map, the pot moves on to the first bill in the list whose ingredient is there; the list order still decides when several are available.
- Chemfuel pot: in a north-south column of pots, the one above covered the lid of the one below while cooking. Fixed in every rotation.
- Chemfuel pot: where two cooking pots touch, the southern one is now always drawn in front (a stew pot could cover the soup pot below it).
- Chemfuel pot: its progress bar (shown with the cursor over the pot) went under the lid of the pot below it.

### Tested
- On RimWorld 1.7 (build 5026): every appliance, with every Vanilla Expanded add-on this mod supports, the drawings of every building (also three side by side and in a column), and a list of over a hundred mods.

## 1.0.3

1.0.3 - Combat Extended support, refinery settings, and the first full test on RimWorld 1.6.

### New
- Combat Extended: the chemfuel smithy (and the large one, with Vanilla Furniture Expanded - Production) gets the recipes Combat Extended adds to the vanilla smithy, ammo included. Combat Extended's own patch for the original mod never reached this version, because it looks for the original's ID.
- Mod settings, with Vanilla Chemfuel Expanded: the synthread and neutroamine this mod adds to the deepchem refinery can each be turned off, if another mod already makes them. Both stay on by default. A change applies after restarting the game; then check what each refinery is making.

### Fixes
- A deepchem refinery set to a product that no longer exists in its list (after turning one off, or after removing a mod) goes back to its first product on load, instead of throwing an error every tick.

### Tested
- On RimWorld 1.6 (the main branch) for the first time in full: every appliance, crops under the sun lamps, the drawings of every building, and Combat Extended. Also on 1.7 (build 5011).

## 1.0.2

1.0.2 - translations, mod settings and a full review against the base game.

### New
- Translated into Spanish (Spain and Latin America), French, Brazilian Portuguese, Italian, German, Polish, Russian, Simplified and Traditional Chinese, Japanese and Korean, with each language's own RimWorld terms. They are machine-assisted drafts: if something reads wrong in your language, please tell me in the comments.
- Mod settings: the warm-up cost of switching an appliance back on can be turned off or scaled from 25% to 300%. Switching off always stops the fuel burn.

### Balance
- Sun lamps grow exactly the zone their growing-zone button makes, like the vanilla one, with a slightly smaller light (as their description always said), for 13 chemfuel a day while lit: what the vanilla sun lamp costs on a chemfuel generator. They used to grow over twice the area for a third of the cost. Crops planted beyond that zone stop growing at night or indoors.
- Heater and cooler burn 2 chemfuel a day at full power (were 3): a campfire's worth of heat.
- The cooler's exhaust carries the heat of its fuel: it vents twice the heat it removes, more than an electric cooler.
- The floodlight only lights at night, as its description says, so it burns half as much.

### Fixes
- The chemfuel excavator burned only a fraction of its fuel (less the further the camera was), and could drill while switched off.
- The smelter, crematorium and excavator heated their room for free while idle. Now a small pilot flame, like the vanilla fueled stove.
- Switching the heater or cooler back on cost 3.75 chemfuel instead of about 0.4.
- The darklight sun lamp burned twice the fuel of the plain one.
- With developer mode on, selecting the heater or cooler logged a red error.
- The chemfuel braziers now count each other for meditation focus.
- The chemfuel grill no longer shares its name with Vanilla Cooking Expanded's grill; other names and typos.

## 1.0.1

1.0.1 - first Workshop release of Chemfuel Appliances Expanded (Continued). Everything listed in the description is new in this continuation; full notes in the 1.0.0 entry of the change notes.

### Changes since 1.0.0
- RimWorld 1.3 to 1.5 are declared too, so the Workshop accepts the upload. That content is kept as the original left it, without updates or testing: on those versions the original mod is the better choice. 1.6 and 1.7 are the maintained versions.
- An unused copy of the Vanilla Furniture Expanded - Power content was removed (it never loaded).

## 1.0.0

1.0.0 - first release of Chemfuel Appliances Expanded (Continued), for RimWorld 1.6 and 1.7 (tested on 1.7).

### New
- Appliances that burn fuel all the time (lamps, sun lamps, braziers, turbines, heater and cooler) can be switched off with the usual toggle (V). Off, they burn nothing; switching back on costs a short warm-up (one hour of consumption plus 2% of the tank, at most a quarter of it).
- Sun lamps work like the vanilla one: dark and burning no fuel at night.
- Vanilla Furniture Expanded - Production: the chemfuel smithy and stove link to its smithy cabinet and kitchen sink.
- Better Architect Menu: each appliance sits in the same menu category as its vanilla counterpart.

### Fixes
- The heater and cooler kept heating, cooling and burning fuel when switched off.
- The crematorium burned fuel while idle.
- The deep fryer and air fryer threw an error when their info panel was opened.
- The darklight brazier had an orange flame instead of the blue one.
- Chemfuel braziers counted three times towards throne room requirements.
- Red errors at startup without Royalty.
- The chemfuel smelter facing south was drawn off its tile.

Moving from the original Appliances Expanded: unsubscribe from it first; your buildings stay in your saves.
