# Changelog

Release notes of Chemfuel Appliances Expanded (Continued), newest first.

## 1.0.7

1.0.7 - The gas turbine is back, and a balance pass over fuel and heat.

### New
- The gas turbine is back, with Vanilla Helixien Gas Expanded: 6000 W for 3600 helixien gas a day. It burns three times more gas than it did in the original, so the industrial generator of that mod gets more out of the same gas. The turbine is cheaper to build for the power it gives. If you have not played your save since 1.0.5, your gas turbines will still be there. If you already loaded and saved it with 1.0.6, they became chemfuel turbines, and those stay as they are.

### Infinite deepchem reactor and chemfuel pump
- The infinite chemfuel pump can be switched off, and uninstalled to move it to another deepchem deposit.
- The infinite deepchem reactor now needs Biofuel refining too, and construction skill 8. It used to ask for less than the pump. The ones you already built stay.
- The reactor's description now says that it needs a deepchem deposit, and that it does not spend it.

### Balance
- Turbines (chemfuel, wood and gas) give off more than twice the heat. ### If you have one in a closed room, add vents or it will get dangerous for your colonists: one vent is enough for one turbine, and three together need two. Outdoors nothing changes.
- Large chemfuel stove: 36 chemfuel a day in use instead of 12.
- Large chemfuel smithy: 20 chemfuel a day in use instead of 15.
- Chemfuel smithy: 10 chemfuel a day in use instead of 20.
- The large stove and smithy still work 50% faster than the normal ones. They used to burn less fuel too, so there was no reason to build the normal ones. Now they burn twice as much.

### Tested
- On RimWorld 1.7 (build 5041): every appliance with Vanilla Furniture Expanded - Power and Production, Vanilla Cooking Expanded and its Stews, Vanilla Chemfuel Expanded, and Vanilla Helixien Gas Expanded; the same with Better Architect Menu and with Combat Extended; and in a list of 176 mods.
- Saves made with versions 1.0.5 and 1.0.6: everything is still there.
- Not tested again on RimWorld 1.6, which gets the same changes.

## 1.0.6

1.0.6 - Darklight for the sun lamp, deepchem production rebalanced, and pipes drawn side by side.

### Darklight (Ideology)
- The sun lamp can be changed to darklight, and crops keep growing under it. The separate darklight sun lamp is gone: the ones in your save become sun lamps, still dark.
- The darklight button of the standing lamp, wall light, floodlight and sun lamp now shows only if your primary ideoligion has the darkness meme. Lights you already changed stay dark and can be changed back. To always have the button, turn that off in the mod settings.

### Removed
- The gas turbine is gone, since Vanilla Helixien Gas Expanded has its own generators. The ones in your save become chemfuel turbines, which cost the same and give the same power, but burn chemfuel: they start empty.

### With Vanilla Chemfuel Expanded
- Chemfuel and deepchem pipes are drawn side by side, so neither hides the other where they share tiles. You can turn it off in the mod settings.
- Deepchem refinery: 24 deepchem make 25 synthread or 5 neutroamine. It used to take 150 deepchem for 35 synthread or 5 neutroamine.
- Infinite deepchem reactor: 24 deepchem a day instead of 83.
- Infinite chemfuel pump (it also needs Vanilla Furniture Expanded - Power): it can only be built over a deepchem deposit, like the infinite deepchem reactor. The ones you already have keep working where they are.

### Fixes
- Chemfuel excavator: the F key showed on the "Allow" button but toggled automatic refuelling instead, because both used the same key. The "Allow" button is gone and F only toggles refuelling. To stop colonists from drilling and refuelling, switch the excavator off (V). One you had forbidden is allowed again.
- Chemfuel crematorium, smelter, deep fryer, large stove and large smithy: their on/off switch is gone, like the base game's fueled smithy and stove. Colonists ignored it and kept working.
- Infinite deepchem reactor: moved to another deposit, it made nothing once the first one was spent.
- Pipes of Vanilla Chemfuel Expanded are no longer drawn joined to a valve of the other kind, nor with a branch towards a chemfuel wall light next to them.
- The heater and the cooler have their shorter descriptions back.

### Tested
- On RimWorld 1.7 (build 5041): every appliance with Vanilla Furniture Expanded - Power and Production, Vanilla Cooking Expanded and its Stews, and Vanilla Chemfuel Expanded; the same with Better Architect Menu and with Combat Extended; and in a list of 175 mods.
- A save made with version 1.0.5: everything is still there, with the darklight sun lamp and the gas turbine converted as above.
- Not tested again on RimWorld 1.6, which gets the same changes.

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
