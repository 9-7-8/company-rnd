This is the handwritten text for the wiki's item pages. tools/wiki_items.py puts it on the pages, and never changes this file.

- Each item starts with "# " and its page name. "# @specimen" and "# @sample" are used for every specimen and tissue sample.
- "@code" lists the C# that the text describes. If that C# changes, the script stops until the text has been checked.
- Headings it uses: What it does, How to get it, How to use it, How it works with other things, Good to know, Related pages,
  Effect path (what the effect path changes) and Finding it (in Best moons, for items that aren't in the moons' normal scrap).

# Featherfall
@code Effects.cs:DamagePatch.Prefix Effects.cs:Effects.LevelOf Effects.cs:Effects.Affecting Kits.cs:Kits.OnHost Kits.cs:KitItem.ItemActivate
## What it does
It reduces the damage you take from falling. At its highest level, you don't take any fall damage.
## Effect path
You take less fall damage. The last three columns show what some example falls would do to you without Plating. Damage is rounded to a whole number, and an exact half goes to the nearest even number.
## How to use it
Once it's researched, it works by itself for everyone in the crew. You don't need to hold or press anything.
## How it works with other things
- **[Plating](Item-Plating.md):** it also reduces fall damage. The two are multiplied together first, then the damage is rounded once.
- **Kits from older saves:** if you still have one running, the stronger of the kit and the researched level counts.
- It only changes damage that the game counts as a fall, or as caused by gravity. It doesn't stop anything that kills you outright.

# Plating
@code Effects.cs:DamagePatch.Prefix Effects.cs:Effects.LevelOf Effects.cs:Effects.Affecting
## What it does
It reduces the damage you take from anything that uses the game's normal damage function, including falls.
## Effect path
You take less damage. The last three columns show what some example hits would do to you without Featherfall. Damage is rounded to a whole number, and an exact half goes to the nearest even number. That's why small hits don't always change at each level.
## How to use it
Once it's researched, it works by itself for everyone in the crew. You don't need to hold or press anything.
## How it works with other things
- **[Featherfall](Item-Featherfall.md):** both reduce fall damage. They're multiplied together first, then the damage is rounded once.
- **Kits from older saves:** if you still have one running, the stronger of the kit and the researched level counts.
- It doesn't stop anything that kills you outright.

# Hushed Steps
@code StealthPatches.cs:HushedStepsPatch.Prefix Effects.cs:Effects.LevelOf
## What it does
It makes noises near you quieter to enemies, and they don't reach as far. It isn't just for footsteps. It works on any noise made within 1.5 m of you, if enemies would hear it using the game's normal noise function.
## Effect path
Noises near you have less range and loudness. The last number column shows an example noise with a range of 30 m. The game can change how far a noise reaches after this, such as when walls are in the way.
## How to use it
Once it's researched, it works by itself for everyone in the crew. You don't need to hold or press anything.
## How it works with other things
- **[Scare Horn](Item-Scare-Horn.md):** it makes the horn's noise quieter, but doesn't change who it stuns.
- **[Music Box Decoy](Item-Music-Box-Decoy.md):** if you're within 1.5 m of the decoy, its noise doesn't reach as far either.
- **Other players:** if several players are within 1.5 m of a noise, the mod only checks one of them. If that player doesn't have Hushed Steps, the noise isn't reduced.
- **[Low Profile](Item-Low-Profile.md):** that makes you harder to see, so the two work separately.

# Low Profile
@code StealthPatches.cs:LowProfilePatch.Hidden StealthPatches.cs:LowProfilePatch.One StealthPatches.cs:LowProfilePatch.Closest StealthPatches.cs:LowProfilePatch.All StealthPatches.cs:LowProfilePatch.AllNonAlloc Effects.cs:Effects.LevelOf
## What it does
It makes enemies need to be closer before they can see you. It changes four of the game's line-of-sight checks.
## Effect path
Those checks can't see you from as far away. The last number column shows an example check with a range of 50 m. The real range is different for each enemy and check, and comes from the game.
## How to use it
Once it's researched, it works by itself for everyone in the crew. You don't need to hold or press anything.
## How it works with other things
- **[Shade Cloak](Item-Shade-Cloak.md) and [Spore Bomb](Item-Spore-Bomb.md):** while one of these hides you, those checks can't see you at any distance.
- **[Hushed Steps](Item-Hushed-Steps.md):** that makes you harder to hear, so the two work separately.
- It doesn't help if an enemy finds you in another way, such as by sound.

# Headlamp
@code GearEffects.cs:GearEffects.Headlamps GearEffects.cs:GearEffects.ToggleLamp Effects.cs:Effects.LevelOf
## What it does
It gives you a hands-free light that everyone can see.
## Effect path
The light reaches further, and the beam gets wider up to 90 degrees.
## How to use it
Press **H** to turn it on or off. You can change the key with `HeadlampKey` in [Settings](Settings.md). It starts switched on, and its light doesn't use a battery.
## How it works with other things
- **[Flashlight](Item-Flashlight.md) and [Pro-flashlight](Item-Pro-flashlight.md):** their upgrades don't change the Headlamp, and its upgrades don't change them.
- **Whole crew:** everyone has their own Headlamp, and each player turns theirs on or off.

# Wayfinder
@code Wayfinder.cs:Wayfinder.Update Effects.cs:Effects.LevelOf
## What it does
It shows a bar at the top of your screen that points towards entrances and exits.
## Effect path
The bar shows more doors, then adds distances.
## How to use it
It works by itself. Outside, it points to ways in. Inside, it points to ways out. `MAIN` is the main entrance and `EXIT` is a fire exit. It only shows a door if it's within 90 degrees of where you're facing, so turn around to look for others. It doesn't show in orbit or at the Company.
## How it works with other things
- Distances don't include height, or how far you'd have to walk. They're flat, straight lines.
- **[LIDAR Pulse](Item-LIDAR-Pulse.md):** that shows the shape of the rooms around you. It doesn't change the bar.

# Fog Vision
@code GearEffects.cs:GearEffects.FogVision Effects.cs:Effects.LevelOf
## What it does
It makes fog look thinner on your own screen, so you can see further.
## Effect path
Fog gets thinner. The mod multiplies the game's fog distance by the number shown. How far you can really see depends on that moon's fog.
## How to use it
Once it's researched, it works by itself for everyone in the crew. It updates every 2 seconds, or straight away if its level changes. It doesn't work at the Company.
## How it works with other things
- It only changes what each player sees on their own screen. Enemies aren't affected.
- It only changes the game's fog. It doesn't clear the glowing dots from a [Spore Bomb](Item-Spore-Bomb.md).

# Hoarding Exoskeleton
@code Exoskeleton.cs:Exoskeleton.Prefix Exoskeleton.cs:Exoskeleton.Postfix Effects.cs:Effects.LevelOf
## What it does
It makes the items you carry feel lighter.
## Effect path
Your items feel lighter. The last number column shows how a carry weight of 2 feels, using the game's own weight numbers. In that number, 1 is you with nothing, and the other 1 is what you're carrying. Only the second part gets lighter.
## How to use it
Once it's researched, it works by itself for everyone in the crew. You don't need to hold or press anything.
## How it works with other things
- The items' real weight doesn't change, so what you drop or pass to someone still has its normal weight.
- It also works on heavy items, such as a [Broken robot](Item-Broken-robot.md) or [Disarmed turret](Item-Disarmed-turret.md). You still need both hands to carry those.
## Good to know
To research it, you first need a [Specimen Jar](Item-Specimen-Jar.md) to catch a Hoarding bug.
## Finding it
Use a [Specimen Jar](Item-Specimen-Jar.md) to catch a Hoarding bug. That page lists the best moons for making the jar. These numbers don't cover where creatures appear.
## Related pages
- [Specimens](Specimens.md)

# Float Vest
@code GearEffects.cs:GearEffects.FloatVest Effects.cs:Effects.LevelOf
## What it does
It makes you sink more slowly, and makes your air run out more slowly.
## Effect path
You sink and lose air more slowly. *Air lasts* is how many times longer it lasts while the game is using it up. How long it normally lasts comes from the game.
## How to use it
Once it's researched, it works by itself for everyone in the crew. You don't need to hold or press anything.
## How it works with other things
- It doesn't give you any air back, or stop you from sinking completely.
- **[Ceiling Hook](Item-Ceiling-Hook.md):** that moves you towards a surface. The vest doesn't change how far or fast it pulls you.

# Recall Beacon
@code GearUse.cs:GearUse.Recall GearUse.cs:GearUse.Use GearItem.cs:GearItem.Update
## What it does
It teleports you back to the ship. It works outside and inside the facility.
## Effect path
At level 2, you keep what you're carrying.
## How to use it
Hold it and left-click. It uses up one of its uses before it teleports you. At level 1, you drop everything you're carrying first. If the beacon has uses left, that includes the beacon.
## How it works with other things
- **[Relay Beacon](Item-Relay-Beacon.md):** unlocking the Recall Beacon lets you research it. Both use [Broken teleporter cores](Item-Broken-teleporter-core.md), so they need the same scrap.
- Each player needs to use a beacon themselves. It only teleports the player who uses it.

# Relay Beacon
@code GearUse.cs:GearUse.Relay GearUse.cs:GearUse.Use GearItem.cs:GearItem.GetItemDataToSave GearItem.cs:GearItem.LoadItemSaveData
## What it does
Its first use marks where you're standing. Use it again to teleport back to that spot.
## Effect path
At level 2, you keep what you're carrying when you teleport.
## How to use it
1. Hold it and left-click to mark a spot. This doesn't use up one of its uses, but **it does start the wait**.
2. Once you've waited, left-click again to return to the spot. This uses up one of its uses. At level 1, you drop what you're carrying first.

If it has uses left, you can return to the same spot again. You can't mark a new spot until the game loads that beacon again.
## How it works with other things
- **[Recall Beacon](Item-Recall-Beacon.md):** this takes you to the ship instead. You can use a Relay Beacon to mark a spot before you go, then use it to return after its wait.
- **Other players:** only your game knows the spot you marked. If you give the beacon to someone else, their first use marks their own spot.
## Good to know
**Use a new beacon on each moon.** Leaving a moon doesn't clear the spot, so the old beacon would send you to the same map coordinates on the next one. The spot isn't saved.

# LIDAR Pulse
@code Lidar.cs:Lidar.Pulse GearUse.cs:GearUse.Use
## What it does
It covers nearby walls, floors and ceilings with glowing dots. Only you can see them.
## Effect path
It reaches further, lasts longer and checks more directions. The dots show where those checks hit something, so the number of dots depends on what's around you. It never checks more than 10,000 directions.
## How to use it
Hold it and left-click. The dots stay where they were made. They don't move when you do.
## How it works with other things
- It doesn't go through walls, so it only shows the surfaces it can reach from your view.
- **[Wayfinder](Item-Wayfinder.md):** that points towards doors, while this shows the shape of the area. They don't change each other.

# Trap Jammer
@code GearUse.cs:GearUse.OnHost GearUse.cs:GearUse.Rearm GearUse.cs:GearUse.Jam TrapItems.cs:TrapItems.ItemFor
## What it does
It switches off nearby turrets and landmines for a while, even through walls.
## Effect path
It reaches further, and keeps traps switched off for longer.
## How to use it
Hold it and left-click. It switches off every active turret and landmine in range, then switches them back on when the time is up. Yellow rings show every turret and landmine in range, including any that were already off.
## How it works with other things
- **[Disarmed turret](Item-Disarmed-turret.md) and [Disarmed landmine](Item-Disarmed-landmine.md):** while a normal trap is off, you can pack it up and take it with you.
- **[Portable Mine](Item-Portable-Mine.md):** the jammer also switches these off, but you can't pack them up.
- If you pack up a trap, it's gone, so it doesn't switch back on.

# Scare Horn
@code GearUse.cs:GearUse.OnHost Weapons.cs:Weapons.StunAll Weapons.cs:Weapons.StunHere
## What it does
It tries to stun every living enemy in range, even through walls. It also makes a loud noise.
## Effect path
It reaches further and stuns for longer. How an enemy reacts to being stunned depends on the game.
## How to use it
Hold it and left-click. **Enemies can hear its noise up to 30 m away**, unless something changes that range. They can be too far away to be stunned, but still hear it.
## How it works with other things
- **[Hushed Steps](Item-Hushed-Steps.md):** it can make the horn's noise quieter and reduce its range. It doesn't change the stun.
- **[Specimen Jar](Item-Specimen-Jar.md):** you can catch a small creature from the jar's list while it's stunned.
- **[Freeze Ray](Item-Freeze-Ray.md):** the horn's stun isn't the same as being frozen, so it doesn't make enemies take double damage.

# Stim Shot
@code GearUse.cs:GearUse.Stim GearUse.cs:GearUse.Use
## What it does
It fills your stamina and makes you faster for a while.
## Effect path
You're faster, and it lasts longer. The speed boost is added to the speed you had when you used it. Your actual speed depends on the game.
## How to use it
Hold it and left-click. Your stamina fills up, then doesn't drop below 60% until the effect ends. Your view also shakes, then wobbles for a moment. If you die, the effect ends.
## How it works with other things
- **More than one dose:** if you use another before the first one ends, their speed boosts multiply. For example, two level 1 doses make you 1.15 x 1.15 = 1.3225 times as fast. Each one still ends at its own time.
- **[Hoarding Exoskeleton](Item-Hoarding-Exoskeleton.md):** that makes your items feel lighter. The Stim Shot changes your movement speed instead, so they work separately. The game decides how both affect your final speed.

# Flare Pack
@code GearUse.cs:GearUse.Flare GearUse.cs:GearUse.OnHost GearUse.cs:GearUse.Use
## What it does
It drops a bright red light that everyone can see.
## Effect path
The light burns for longer. It isn't brighter, and doesn't reach further.
## How to use it
Hold it and left-click. The flare appears 0.6 m in front of you, and its light reaches 18 m. You can't move it or pick it up again.
## How it works with other things
- The mod doesn't make the flare attract or scare enemies.
- **[Headlamp](Item-Headlamp.md):** that light moves with you, but a flare stays where it is. They don't change each other.

# Specimen Jar
@code Specimens.cs:Specimens.CanJar Specimens.cs:Specimens.HostJar GearUse.cs:GearUse.Use Weapons.cs:Weapons.IsShrunk
## What it does
It catches small creatures as specimens, and takes tissue samples from big ones. You can research or sell what you get.
## Effect path
You can reach further. From level 3, you can also catch small creatures while they're awake. You can always reach big creatures from 2 m further away than small ones.
## How to use it
Get close to the creature, point towards it and left-click. It can be up to 55 degrees from the middle of your view. The item appears at your feet.
- **Small creatures:** they need to be dead, stunned or shrunk until the jar is at effect level 3. The creature is removed from the moon.
- **Big creatures:** they need to be alive, but not stunned. Each one only gives one sample, and stays where it is.

The jar only checks the closest creature it can reach. If it can't use that one, it doesn't try another. A failed try doesn't use up one of its uses, and you only have to wait 0.5 seconds.
## How it works with other things
- **[Shrink Ray](Item-Shrink-Ray.md):** you can catch a small creature from the list while it's shrunk.
- **[Scare Horn](Item-Scare-Horn.md), [Stasis Mine](Item-Stasis-Mine.md), [Arc Rifle](Item-Arc-Rifle.md) and [Freeze Ray](Item-Freeze-Ray.md):** you can catch one while it's stunned by one of these. The Freeze Ray needs to freeze it first, because a chill isn't a stun.
- **[Stun grenade](Item-Stun-grenade.md) upgrades:** their extra stun works too.
- [Specimens](Specimens.md) lists the 7 small creatures and 4 big ones it works with.

# Spore Bomb
@code Specimens.cs:Specimens.OnHost Specimens.cs:Specimens.Placed Specimens.cs:Specimens.Unseen Specimens.cs:PlacedThing.LateUpdate GearUse.cs:GearUse.Use
## What it does
It makes a cloud where you're standing. Players inside it are hidden from four of the game's line-of-sight checks.
## Effect path
The cloud is bigger and lasts longer.
## How to use it
Hold it and left-click. You're hidden while you're inside the cloud. Other players can use it too. It disappears when its time is up, or when the ship goes into orbit. You can't pick it up again.
## How it works with other things
- **[Shade Cloak](Item-Shade-Cloak.md):** either one hides you from the same checks, so using both doesn't hide you any better.
- **[Low Profile](Item-Low-Profile.md):** it changes the same checks. Inside the cloud, they can't see you at any distance.
- It doesn't help if an enemy finds you in another way, such as by sound.
## Finding it
Catch a Spore lizard with a [Specimen Jar](Item-Specimen-Jar.md). That page lists the best moons for making the jar. These numbers don't cover where creatures appear.

# Slime Trap
@code Specimens.cs:Specimens.OnHost Specimens.cs:Specimens.Placed Specimens.cs:PlacedThing.LateUpdate GearUse.cs:GearUse.Use
## What it does
It makes a puddle that slows enemies, but not players.
## Effect path
The puddle lasts longer. It doesn't get bigger, or slow enemies more.
## How to use it
Hold it and left-click. The puddle appears on the ground 1.2 m in front of you. Enemies within 2.5 m of its middle can't move faster than 1.2, in the game's own speed units. It disappears when its time is up, or when the ship goes into orbit. You can't pick it up again.
## How it works with other things
- This is a speed limit. An enemy that's already slower than 1.2 doesn't speed up.
- **[Shrink Ray](Item-Shrink-Ray.md) and [Freeze Ray](Item-Freeze-Ray.md):** if they slow the same enemy too, each one only ever lowers its speed. They don't replace a lower limit with a higher one.
- It doesn't stun anything, so it won't let you catch a lively creature in a [Specimen Jar](Item-Specimen-Jar.md).
## Finding it
Catch a Hygrodere with a [Specimen Jar](Item-Specimen-Jar.md). That page lists the best moons for making the jar. These numbers don't cover where creatures appear.

# Ceiling Hook
@code Specimens.cs:Specimens.Hook Specimens.cs:Specimens.Pull Specimens.cs:Specimens.PullAfter GearUse.cs:GearUse.Use
## What it does
It pulls you towards the surface you're looking at, such as a ledge or ceiling.
## Effect path
You can hook onto surfaces that are further away. The pull itself doesn't get faster or last longer.
## How to use it
Look at a surface and left-click. After 0.15 seconds, it pulls you at up to 18 m a second, for up to 1.2 seconds. That means one pull can't move you more than about 21.6 m, even if the hook reaches further. Walls can stop you sooner. It also resets your falling speed while it pulls.

**If there's nothing in reach, you still lose a use.**
## How it works with other things
- **[Featherfall](Item-Featherfall.md):** the hook resets your falling speed while it pulls, but you can still fall afterwards. Featherfall reduces the damage from that fall.
- It only moves the player who uses it.
## Finding it
Catch a Snare flea with a [Specimen Jar](Item-Specimen-Jar.md). That page lists the best moons for making the jar. These numbers don't cover where creatures appear.

# Shade Cloak
@code Specimens.cs:Specimens.Cloak Specimens.cs:Specimens.Unseen Specimens.cs:Specimens.OnHost GearUse.cs:GearUse.Use
## What it does
It hides you from four of the game's line-of-sight checks for a short time.
## Effect path
It hides you for longer. The message when you use it rounds the time to whole seconds, but the effect lasts for the full time in the table.
## How to use it
Hold it and left-click. You can put it away while the effect lasts. Using another one starts the timer again. The two times aren't added together.
## How it works with other things
- **[Spore Bomb](Item-Spore-Bomb.md):** either one hides you from the same checks, so using both doesn't hide you any better.
- **[Low Profile](Item-Low-Profile.md):** it changes the same checks. While you're cloaked, they can't see you at any distance.
- It doesn't help if an enemy finds you in another way, such as by sound.
## Finding it
Catch a Bracken with a [Specimen Jar](Item-Specimen-Jar.md). That page lists the best moons for making the jar. These numbers don't cover where creatures appear.

# Stasis Mine
@code Specimens.cs:Specimens.OnHost Specimens.cs:Specimens.Placed Specimens.cs:PlacedThing.LateUpdate GearUse.cs:GearUse.Use Weapons.cs:Weapons.StunAll
## What it does
It stuns the first living enemy that gets close, then disappears.
## Effect path
The stun lasts longer. The mine's reach doesn't change. How an enemy reacts to being stunned depends on the game.
## How to use it
Hold it and left-click. The mine appears on the ground 1.2 m in front of you. It's set off when an enemy comes within 1.3 m. Players don't set it off. It lasts up to 600 seconds (10 minutes), but disappears if the ship goes into orbit. You can't pick it up again.
## How it works with other things
- **[Freeze Ray](Item-Freeze-Ray.md):** the mine's stun doesn't give enemies the Freeze Ray's double damage.
- **[Specimen Jar](Item-Specimen-Jar.md):** you can catch a small creature from the jar's list while it's stunned.
- **[Trap Jammer](Item-Trap-Jammer.md):** it only switches off turrets and landmines, so it doesn't affect a Stasis Mine.
## Finding it
Catch a Coil-head with a [Specimen Jar](Item-Specimen-Jar.md). That page lists the best moons for making the jar. These numbers don't cover where creatures appear.

# Music Box Decoy
@code Specimens.cs:Specimens.OnHost Specimens.cs:Specimens.Placed Specimens.cs:PlacedThing.LateUpdate GearUse.cs:GearUse.Use
## What it does
It plays a tune, and makes a noise that enemies can hear. How each enemy reacts depends on the game.
## Effect path
It plays for longer. Its noise doesn't get louder or reach further.
## How to use it
Hold it and left-click. The decoy appears 1.2 m in front of you, and makes its noise about once a second. Enemies can hear the noise up to 30 m away, unless something changes that range. The decoy disappears when its time is up, or when the ship goes into orbit. You can't pick it up again.
## How it works with other things
- **[Hushed Steps](Item-Hushed-Steps.md):** if a player within 1.5 m of the decoy has this, the noise can be quieter and not reach as far. Stand further away to avoid this.
- It doesn't hide you. Enemies can still see you unless something else hides you.
## Finding it
Catch a Jester with a [Specimen Jar](Item-Specimen-Jar.md). That page lists the best moons for making the jar. These numbers don't cover where creatures appear.

# Breaching Hammer
@code Weapons.cs:HammerPatch.Postfix Weapons.cs:Weapons.MakeCopies VanillaUpgrades.cs:VanillaUpgrades.Refresh
## What it does
It's a Shovel with a hit strength of 2, and it can unlock locked doors. A Shovel without upgrades has a hit strength of 1.
## How to use it
Swing it like a Shovel. If your swing reaches a locked door up to 2.2 m ahead, the door unlocks. The mod doesn't change how fast it swings. Its item weight is at least 1.12, where 1 is weightless.
## How it works with other things
- **[Shovel](Item-Shovel.md) upgrades:** they don't change the hammer. A Shovel at effect level 3 or above hits harder.
- **[Freeze Ray](Item-Freeze-Ray.md):** frozen enemies take double damage from hits that use the game's normal enemy-hit function. The mod's notes say this includes Shovel hits. The hammer is a copy of the Shovel, but we haven't confirmed that its hits count too.

# Portable Mine
@code Weapons.cs:MineArmsPatch.Prefix Weapons.cs:Weapons.SafeSpot Weapons.cs:Weapons.PlaceMine Weapons.cs:Weapons.ArmWhenClear Weapons.cs:EnemyTripsMine.Update TrapItems.cs:TrapItems.ItemFor
## What it does
You throw it like a Stun grenade. When its timer ends, it becomes a real landmine instead of exploding. **Players and enemies can both set it off.**
## How to use it
Throw it and move away.
- **If it's more than 2 m from you** (not counting height) when the timer ends, the mine appears where it is.
- **If it's closer, or still in your hands,** the mine appears up to 2.5 m ahead of you. Walls can bring it closer, but it's always placed at least 1.3 m away.
- **When it arms:** it stays off for at least 1 second, then waits for every living player to be at least 1.6 m away. After waiting up to 10 more seconds, **it arms even if someone is still close**.
- An enemy within 1.3 m sets it off once it's armed. Players can set it off in the same way as the game's landmines.
## How it works with other things
- **[Trap Jammer](Item-Trap-Jammer.md):** it can switch off an armed mine for a while.
- **[Disarmed landmine](Item-Disarmed-landmine.md):** you can use one for this mine's research. You can't pack up a Portable Mine to get one, though.
- **[Frag Grenade](Item-Frag-Grenade.md):** you need to unlock Portable Mine first.
- The explosion comes from the game, so the game decides how much damage it does.

# Frag Grenade
@code Weapons.cs:GrenadePatch.Postfix Weapons.cs:NoFlashPatch.Prefix Weapons.cs:Weapons.Vanish VanillaUpgrades.cs:VanillaUpgrades.OnStunGrenade
## What it does
It explodes instead of flashing. **The explosion can hurt enemies and players, including you.**
## Effect path
Both radii get bigger, and the non-lethal damage goes up. The table shows the numbers the mod gives to the game's explosion function. The game decides what happens to each target, and what can block the explosion.
## How to use it
Throw it like a Stun grenade, and get well outside its damage radius. It disappears after it explodes. It uses your current effect level when it explodes, not the one from when you bought it.
## How it works with other things
- **[Stun grenade](Item-Stun-grenade.md) upgrades:** they don't change Frag Grenades, and Frag Grenade upgrades don't change Stun grenades.
- **[Freeze Ray](Item-Freeze-Ray.md):** the double damage only works on hits that use the game's normal enemy-hit function. We haven't confirmed whether explosions use it.
- **[Portable Mine](Item-Portable-Mine.md):** Frag Grenade upgrades don't change a mine's explosion.

# Company Shotgun
@code Shop.cs:Shop.ItemsFor Research.cs:Research.Give VanillaUpgrades.cs:VanillaUpgrades.HitHarder
## What it does
It gives you the game's own Shotgun, loaded. More shells are their own research: [Shotgun Shells](Item-Shotgun-Shells.md). Its price is worked out from its damage, like every weapon: see [Weapons](Weapons.md).
## How to use it
Use it in the same way as any other Shotgun. You can't tell this Shotgun apart from one you find.
## How it works with other things
- **[Shotgun](Item-Shotgun.md) upgrades:** its damage, shell and reload upgrades also apply to this gun. They're researched separately from the Company Shotgun's yield path.
- **Yield:** each level adds another Shotgun to each purchase. For robots, each level adds one more to a batch.
- **[Freeze Ray](Item-Freeze-Ray.md):** frozen enemies take double damage from hits that use the game's normal enemy-hit function. The mod's notes say this includes guns, but we haven't confirmed it for the Shotgun.
## Finding it
You need a Shotgun or Ammo to unlock this. If you already have either one, you can put it on a bench.

# Company Knife
@code WeaponResearch.cs:WeaponResearch.PriceOf WeaponResearch.cs:WeaponResearch.AddModded Shop.cs:Shop.ItemsFor
## What it does
It gives you the game's own [Kitchen knife](Item-Kitchen-knife.md), the one the Butler drops: quick stabs of 1 damage, one every 0.43 s. The Kitchen knife's own upgrades apply to it too. Its price is worked out from its damage: see [Weapons](Weapons.md).
## How to use it
Use it in the same way as any other Kitchen knife. You can't tell it apart from one the Butler drops.
## How it works with other things
- **[Kitchen knife](Item-Kitchen-knife.md) upgrades:** they apply to it too, because it is a Kitchen knife.
- **[Freeze Ray](Item-Freeze-Ray.md):** frozen enemies take double damage from hits that use the game's normal enemy-hit function. We haven't confirmed it for the knife.

# Shotgun Shells
@code WeaponResearch.cs:WeaponResearch.PriceOf WeaponResearch.cs:WeaponResearch.AddModded Shop.cs:Shop.ItemsFor
## What it does
It gives you shells for the Shotgun, one per purchase. A shell does up to 5 damage (close up). The price matches Buyable Shotgun Plus's shells ($20, or its own setting).
## How to use it
Load them into any Shotgun, the same as shells you find.
## How it works with other things
- **[Company Shotgun](Item-Company-Shotgun.md):** it comes loaded, so you only need shells for reloads.
- **[Shotgun](Item-Shotgun.md) upgrades:** the shell upgrade lets a Shotgun hold more of them.

# Turret SMG
@code Weapons.cs:Weapons.Fire Weapons.cs:Weapons.OnHostHit Weapons.cs:Weapons.Aim Weapons.cs:Weapons.StunAll
## What it does
It's a battery gun that fires quickly. Each hit does 1 damage and tries to stun the enemy for 0.5 seconds.
## How to use it
Left-click for each shot. A shot hits the closest living enemy along your aim, unless a wall is in the way. Your aim is 0.3 m wide on each side. Use the ship's charger to recharge it. It has no effect path, so you can't upgrade its damage or stun.
## How it works with other things
- **[Disarmed turret](Item-Disarmed-turret.md):** you can use one for its research.
- **[Freeze Ray](Item-Freeze-Ray.md):** a hit on a frozen enemy does 2 damage instead of 1.
- **[Specimen Jar](Item-Specimen-Jar.md):** you could catch a small creature during the stun, but it only lasts 0.5 seconds.
## Good to know
Its model is copied from the game's turret. In 0.5.2, it can look see-through (fixed in 0.5.3). It can also sit at an odd angle.

# Arc Rifle
@code Weapons.cs:Weapons.Fire Weapons.cs:Weapons.OnHostHit Weapons.cs:Weapons.Aim Weapons.cs:Weapons.StunAll
## What it does
It's a battery gun that damages and stuns the enemy it hits.
## Effect path
It does more damage and stuns for longer. Whether a hit kills an enemy depends on its health, which comes from the game.
## How to use it
Left-click to fire. A shot hits the closest living enemy along your aim, unless a wall is in the way. Your aim is 0.3 m wide on each side. Use the ship's charger to recharge it.
## How it works with other things
- **[Shrink Ray](Item-Shrink-Ray.md) and [Freeze Ray](Item-Freeze-Ray.md):** you need to unlock the Arc Rifle before you can unlock either one.
- **Frozen enemies:** the Arc Rifle does double damage to enemies frozen by a Freeze Ray. Its stun doesn't double.
- **[Specimen Jar](Item-Specimen-Jar.md):** you can catch a small creature from the jar's list while it's stunned.
## Finding it
If you already have an Apparatus, you can use it for this.

# Shrink Ray
@code Weapons.cs:Weapons.Fire Weapons.cs:Weapons.OnHostHit Weapons.cs:Weapons.Aim Weapons.cs:Weapons.Shrink Weapons.cs:Weapons.ShrinkFor Specimens.cs:Specimens.CanJar
## What it does
It's a battery gun that makes an enemy half its normal size. The enemy can't move faster than 2.5, in the game's own speed units. The beam itself doesn't do any damage.
## Effect path
The enemy stays shrunk for longer. Its size and speed limit stay the same.
## How to use it
Left-click to fire. A shot hits the closest living enemy along your aim, unless a wall is in the way. Your aim is 0.3 m wide on each side. If you hit a shrunk enemy again, its timer starts again. The times aren't added together. Use the ship's charger to recharge the gun.
## How it works with other things
- **[Specimen Jar](Item-Specimen-Jar.md):** you can catch a small creature from the jar's list while it's shrunk. Shrinking a big creature doesn't let you catch it.
- **[Slime Trap](Item-Slime-Trap.md) and [Freeze Ray](Item-Freeze-Ray.md):** if they slow the same enemy too, each one only ever lowers its speed. They don't replace a lower limit with a higher one.
- **[Arc Rifle](Item-Arc-Rifle.md):** you need to unlock it first.

# Freeze Ray
@code Weapons.cs:Weapons.Fire Weapons.cs:Weapons.OnHostHit Weapons.cs:Weapons.Aim FreezeRay.cs:FreezeRay.OnHostHit FreezeRay.cs:FreezeRay.Chill FreezeRay.cs:FreezeRay.Freeze FreezeRay.cs:FreezeRay.SlowWhileChilled FreezeRay.cs:FreezeRay.ChillFor FreezeRay.cs:ShatterPatch.Prefix
## What it does
It's a battery gun that chills and slows an enemy, then freezes it after enough hits. Frozen enemies take double damage from hits that use the game's normal enemy-hit function. The beam itself doesn't do any damage.
## Effect path
It takes fewer hits to freeze an enemy, but never fewer than 2. The freeze also lasts longer.
## How to use it
Left-click to fire. A shot hits the closest living enemy along your aim, unless a wall is in the way. Your aim is 0.3 m wide on each side.
- **Chill:** each hit before the freeze starts the chill's 6-second timer again. If that timer runs out, the hit count starts again too.
- **Slow:** for each hit, a chilled enemy loses 20% of the speed it had when the chill began. The slow never sets its speed limit below 0.5, in the game's own units.
- **Freeze:** the last hit you need stuns the enemy. It takes double damage until the freeze ends.

Use the ship's charger to recharge it.
## How it works with other things
- **[Turret SMG](Item-Turret-SMG.md) and [Arc Rifle](Item-Arc-Rifle.md):** both do double damage to frozen enemies. Their stuns don't double.
- **Other weapons:** the mod's notes say the double damage also works with the [Shovel](Item-Shovel.md), [Kitchen knife](Item-Kitchen-knife.md) and guns, but we haven't confirmed how each of the game's weapons does its damage.
- **Other stuns:** these don't cause double damage. Only the Freeze Ray's own freeze does.
- **[Specimen Jar](Item-Specimen-Jar.md):** you can catch a small creature from the jar's list while it's frozen. A chill isn't enough, because it isn't a stun.
- **[Arc Rifle](Item-Arc-Rifle.md):** you need to unlock it first.

# Shovel
@code VanillaUpgrades.cs:VanillaUpgrades.Refresh VanillaUpgrades.cs:VanillaUpgrades.Wait VanillaUpgrades.cs:VanillaUpgrades.IdFor VanillaUpgrades.cs:ShovelSwingPatch.Transpiler
## What it does
It's a vanilla melee weapon. Upgrades make it hit harder, and shorten the waits while you raise it to swing.
## Effect path
Its hit strength goes up by 1 at each level. How much health an enemy has comes from the game.
## How to use it
Use it in the usual way. Upgrades work by themselves. The cooldown path only changes the waits while you raise the Shovel, so the whole swing doesn't get faster by the same amount.
## How it works with other things
- **[Breaching Hammer](Item-Breaching-Hammer.md):** Shovel upgrades don't change it. The hammer's hit strength stays at 2, so a Shovel matches it at effect level 2 and beats it from level 3.
- **[Freeze Ray](Item-Freeze-Ray.md):** the mod's notes say that Shovel hits do double damage to frozen enemies. We haven't confirmed it in the game's own code.

# Kitchen knife
@code VanillaUpgrades.cs:VanillaUpgrades.Refresh VanillaUpgrades.cs:KnifePatch.Postfix
## What it does
It's a vanilla melee weapon. Upgrades make it hit harder, and let it do damage again sooner.
## Effect path
It does 1 more damage per hit at each level above 1. This is added to its normal damage, which comes from the game and is rounded to a whole number.
## How to use it
Use it in the usual way. Upgrades work by themselves. The cooldown path shortens the wait before it can do damage again, but doesn't change its animation. Stabbing too soon still won't do any damage.
## How it works with other things
- **[Freeze Ray](Item-Freeze-Ray.md):** the mod's notes say that knife hits do double damage to frozen enemies. We haven't confirmed it in the game's own code.
- **[Shovel](Item-Shovel.md):** their upgrades are separate.
## Finding it
If you already have a Kitchen knife, you can use it for these upgrades too.

# Flashlight
@code VanillaUpgrades.cs:VanillaUpgrades.Refresh VanillaUpgrades.cs:VanillaUpgrades.IdFor
## What it does
It's a vanilla light. Upgrades make it brighter, make its light reach further, and make its battery last longer.
## Effect path
The light gets brighter and reaches further, by the same percentage. Its normal brightness and range come from the game.
## How to use it
Use and charge it in the usual way. Upgrades work by themselves.
## How it works with other things
- **[Pro-flashlight](Item-Pro-flashlight.md):** it has its own upgrades, so upgrading one doesn't upgrade the other.
- **[Headlamp](Item-Headlamp.md):** Flashlight upgrades don't change it. You can use a Flashlight to research the Headlamp or [Flare Pack](Item-Flare-Pack.md), though.

# Pro-flashlight
@code VanillaUpgrades.cs:VanillaUpgrades.Refresh VanillaUpgrades.cs:VanillaUpgrades.IdFor
## What it does
It's a vanilla light. Upgrades make it brighter, make its light reach further, and make its battery last longer.
## Effect path
The light gets brighter and reaches further, by the same percentage. Its normal brightness and range come from the game.
## How to use it
Use and charge it in the usual way. Upgrades work by themselves.
## How it works with other things
- **[Flashlight](Item-Flashlight.md):** it has its own upgrades, so upgrading one doesn't upgrade the other.
- **[Headlamp](Item-Headlamp.md):** Pro-flashlight upgrades don't change it. You can use a Pro-flashlight to research the Headlamp or [Flare Pack](Item-Flare-Pack.md), though.

# Walkie-talkie
@code VanillaUpgrades.cs:VanillaUpgrades.Refresh
## What it does
It's a vanilla radio. Upgrades let it pick up voices from further away, and make its battery last longer.
## Effect path
It picks up voices from further away. Its normal range comes from the game. This isn't the distance between two Walkie-talkies.
## How to use it
Use and charge it in the usual way. Upgrades work by themselves.
## How it works with other things
- **[Hushed Steps](Item-Hushed-Steps.md):** it doesn't change the Walkie-talkie's pickup range.

# Boombox
@code VanillaUpgrades.cs:VanillaUpgrades.Refresh
## What it does
It's a vanilla music player. Upgrades make its battery last longer.
## How to use it
Use and charge it in the usual way. Upgrades work by themselves. They don't change its volume or how far its music reaches.
## How it works with other things
- **[Music Box Decoy](Item-Music-Box-Decoy.md):** this is a separate item, so Boombox upgrades don't change it.

# Jetpack
@code VanillaUpgrades.cs:VanillaUpgrades.Refresh
## What it does
It's a vanilla Jetpack. Upgrades give it more thrust, and make each charge last longer. The bench calls this charge fuel.
## Effect path
It gives you more thrust. The table shows how much it increases the Jetpack's acceleration. Its normal thrust, and your final speed, come from the game.
## How to use it
Use and charge it in the usual way. Upgrades work by themselves. **Extra thrust speeds you up more quickly, so be careful.** The mod doesn't change the Jetpack's safety limits.
## How it works with other things
- **[Featherfall](Item-Featherfall.md):** it can reduce your damage if the game counts it as a fall. It doesn't prevent other kinds of damage or instant deaths.
- You can also use a Jetpack to research Featherfall, because its name matches the `air` tag.

# Extension ladder
@code VanillaUpgrades.cs:VanillaUpgrades.Tick
## What it does
It's a vanilla ladder. Upgrades make it stay up for longer.
## How to use it
Place it in the usual way. Upgrades slow its timer while it's up. They don't make it taller. How long it normally stays up comes from the game.
## How it works with other things
- **[Ceiling Hook](Item-Ceiling-Hook.md):** it's another way to climb. Their upgrades are separate.

# Lockpicker
@code VanillaUpgrades.cs:LockPickPatch.Postfix
## What it does
It's a vanilla tool that unlocks doors. Upgrades make it pick locks faster.
## How to use it
Use it in the usual way. Upgrades speed up every lock while it's being picked. How long that normally takes comes from the game.
## How it works with other things
- **[Breaching Hammer](Item-Breaching-Hammer.md):** it can also unlock doors. Lockpicker upgrades don't change it.

# TZP-Inhalant
@code VanillaUpgrades.cs:VanillaUpgrades.SlowDrain
## What it does
It's a vanilla inhalant. Upgrades make each can last longer.
## How to use it
Use it in the usual way. While you're holding it, upgrades make the can empty more slowly. They don't make its effects stronger.
## How it works with other things
- **[Stim Shot](Item-Stim-Shot.md):** this is a separate item. TZP-Inhalant upgrades don't change it. The mod hasn't got a rule for using both together, so what happens depends on the game.

# Radar-booster
@code VanillaUpgrades.cs:RadarFlashPatch.Postfix
## What it does
It's a vanilla radar tool. Upgrades make its flash recharge faster.
## How to use it
Use it in the usual way. Upgrades make the wait between flashes shorter. They don't change its flash or radar range. How long the wait normally is comes from the game.
## How it works with other things
- **[Stun grenade](Item-Stun-grenade.md):** its upgrades don't change the Radar-booster's flash.

# Spray paint
@code VanillaUpgrades.cs:VanillaUpgrades.SlowDrain
## What it does
It's a vanilla paint can. Upgrades make each can last longer.
## How to use it
Use it in the usual way. While you're holding it, upgrades make the can empty more slowly. They don't change the paint itself.
## How it works with other things
- **[Weed killer](Item-Weed-killer.md):** this has its own upgrades. Upgrading one doesn't upgrade the other.

# Weed killer
@code VanillaUpgrades.cs:VanillaUpgrades.SlowDrain
## What it does
It's a vanilla spray bottle. Upgrades make each bottle last longer.
## How to use it
Use it in the usual way. While you're holding it, upgrades make the bottle empty more slowly. They don't change how well it works.
## How it works with other things
- **[Spray paint](Item-Spray-paint.md):** this has its own upgrades. Upgrading one doesn't upgrade the other.

# Stun grenade
@code VanillaUpgrades.cs:VanillaUpgrades.OnStunGrenade Weapons.cs:GrenadePatch.Postfix Weapons.cs:Weapons.StunHere
## What it does
It's a vanilla grenade. From effect level 2, upgrades also stun living enemies in a set range, even through walls.
## Effect path
From level 2, it adds a stun that gets bigger and lasts longer. Level 1 adds nothing, so there's no extra radius or time to show. How an enemy reacts to being stunned depends on the game.
## How to use it
Throw it in the usual way. It still has its normal flash. The extra stun only checks how far away enemies are, so walls don't block it. This path doesn't change how the normal flash affects players.
## How it works with other things
- **[Frag Grenade](Item-Frag-Grenade.md) and [Portable Mine](Item-Portable-Mine.md):** Stun grenade upgrades don't change either one. You can use Stun grenades to research both, though. You need to unlock Portable Mine before Frag Grenade.
- **[Specimen Jar](Item-Specimen-Jar.md):** you can catch a small creature from the jar's list while it's stunned.
- **[Freeze Ray](Item-Freeze-Ray.md):** this stun doesn't make enemies take double damage.

# Zap gun
@code VanillaUpgrades.cs:VanillaUpgrades.Wait VanillaUpgrades.cs:ZapScanPatch.Transpiler VanillaUpgrades.cs:ZapLockOnPatch.Transpiler VanillaUpgrades.cs:VanillaUpgrades.Refresh
## What it does
It's a vanilla stun gun. Upgrades shorten its scanning and lock-on waits, and make its battery last longer.
## Effect path
Its scanning and lock-on waits get shorter. The normal waits come from the game, so the table shows the share of each one that's left.
## How to use it
Use and charge it in the usual way. Upgrades work by themselves. The effect path doesn't change its damage or range.
## How it works with other things
- **[Arc Rifle](Item-Arc-Rifle.md), [Shrink Ray](Item-Shrink-Ray.md) and [Freeze Ray](Item-Freeze-Ray.md):** Zap gun upgrades don't change these battery guns.
- **[Specimen Jar](Item-Specimen-Jar.md):** you can catch a small creature from the jar's list while the game counts it as stunned.

# Shotgun
@code VanillaUpgrades.cs:VanillaUpgrades.HitHarder VanillaUpgrades.cs:VanillaUpgrades.MoreShells VanillaUpgrades.cs:VanillaUpgrades.Wait VanillaUpgrades.cs:ShotgunReloadPatch.Transpiler
## What it does
It's a vanilla gun. Upgrades make it do more damage, hold more shells and reload faster.
## Effect path
Each hit does 1 more damage at each level above 1. This is added to its normal damage. The game works that out, so the total depends on the shot. Only shots fired by players get the extra damage.
## How to use it
Use and reload it in the usual way. You still need Ammo for every shell. The cooldown path shortens the waits during a reload. It doesn't change how often you can fire.
## How it works with other things
- **[Company Shotgun](Item-Company-Shotgun.md):** this gives you the same kind of Shotgun, so these upgrades apply to it too. Its yield path is separate, and is listed on its own page.
- **[Freeze Ray](Item-Freeze-Ray.md):** frozen enemies take double damage from hits that use the game's normal enemy-hit function. The mod's notes say this includes guns, but we haven't confirmed it for the Shotgun.
- **[Turret SMG](Item-Turret-SMG.md):** Shotgun upgrades don't change it. You can use a Shotgun to research it, though.

# @specimen
@code Specimens.cs:Specimens.CanJar Specimens.cs:Specimens.HostJar Specimens.cs:Specimens.KindOf UsableItems.cs:UsableItems.SpawnScrapByName Codex.cs:Codex.Collection
## What it does
This specimen comes from catching a {creature}. You can use it to research {makes}, or sell it.
## How to get it
1. Get a [Specimen Jar](Item-Specimen-Jar.md) with a use left.
2. Find a {creature}. If the jar's effect level is below 3, it needs to be dead, stunned or shrunk. From level 3, it can be awake.
3. Get close, point the jar at it and left-click. If it's the closest creature in reach, it's caught. The specimen appears at your feet, and the creature is removed from the moon.

The jar recognises it if its full name in the game's code is one of these: {names}. Capital letters don't matter.
## How to use it
Put it on an idle robot's bench at the Company to use it for research. You can sell it instead. The first time anyone puts one on a bench, it's ticked on `RND COLLECTION`. It stays ticked even if you take it back.
## How it works with other things
- **[Shrink Ray](Item-Shrink-Ray.md):** you can catch a {creature} while it's shrunk.
- **[Scare Horn](Item-Scare-Horn.md), [Stasis Mine](Item-Stasis-Mine.md), [Arc Rifle](Item-Arc-Rifle.md) and [Freeze Ray](Item-Freeze-Ray.md):** if one of these stuns it, you can catch it then. The Freeze Ray needs to freeze it first. How the {creature} reacts to a stun depends on the game.
## Finding it
You get it by catching a {creature} with a [Specimen Jar](Item-Specimen-Jar.md). That page lists the best moons for making the jar. These numbers don't cover where creatures appear.

# @sample
@code Specimens.cs:Specimens.CanJar Specimens.cs:Specimens.HostJar Specimens.cs:Specimens.KindOf UsableItems.cs:UsableItems.SpawnScrapByName Codex.cs:Codex.Collection
## What it does
This tissue sample comes from a living {creature}. You can use it to research {makes}, or sell it.
## How to get it
1. Get a [Specimen Jar](Item-Specimen-Jar.md) with a use left.
2. Find a living {creature} that nobody has taken a sample from. It doesn't need to be stunned.
3. Get close, point the jar at it and left-click. If it's the closest creature in reach, you get a sample. The sample appears at your feet. The creature stays where it is, **and is still dangerous**.

You can reach big creatures like this from 2 m further away than small ones. Each one only gives one sample. The jar recognises it if its full name in the game's code is one of these: {names}. Capital letters don't matter.
## How to use it
Put it on an idle robot's bench at the Company to use it for research. You can sell it instead. The first time anyone puts one on a bench, it's ticked on `RND COLLECTION`. It stays ticked even if you take it back.
## How it works with other things
- **[Specimen Jar](Item-Specimen-Jar.md):** its effect upgrades let you take a sample from further away. The jar never catches the {creature} itself, even if it's shrunk.
- **[Shrink Ray](Item-Shrink-Ray.md):** you don't need to shrink a big creature to take a sample.
## Finding it
You get it from a living {creature}, using a [Specimen Jar](Item-Specimen-Jar.md). That page lists the best moons for making the jar. These numbers don't cover where creatures appear.

# Broken teleporter core
@code UsableItems.cs:UsableItems.Register
## What it does
You can use it to research the [Recall Beacon](Item-Recall-Beacon.md) and [Relay Beacon](Item-Relay-Beacon.md), or sell it. It doesn't teleport you by itself.
## How to get it
Look for it as normal scrap on moons. The spawn weight isn't a percentage. Its share of a moon's scrap depends on what else is on that moon's list.
## How to use it
Put it on an idle robot's bench at the Company. Unlock the Recall Beacon before using cores to unlock the Relay Beacon.
## How it works with other things
- Each core only counts for one project. Choose which beacon and path it goes towards before the ship leaves that day.

# Cracked jetpack thruster
@code UsableItems.cs:UsableItems.Register
## What it does
You can use it to research [Featherfall](Item-Featherfall.md) and [Jetpack](Item-Jetpack.md) upgrades, or sell it. You can't fly with it.
## How to get it
Look for it as normal scrap on moons. The spawn weight isn't a percentage. Its share of a moon's scrap depends on what else is on that moon's list.
## How to use it
Put it on an idle robot's bench at the Company, then choose its project.
## How it works with other things
- Each thruster only counts for one project. Choose between Featherfall and Jetpack upgrades before the ship leaves that day.

# Broken robot
@code BrokenRobotItem.cs:BrokenRobotOnEveryMoon.Prefix BrokenRobotItem.cs:BrokenRobotOnEveryMoon.Spot BrokenRobotItem.cs:BrokenRobotItem.PaletteFor Research.cs:Research.Complete
## What it does
A robot can repair it into a new research robot. You can sell it instead.
## How to get it
Look for it on moons. It's on every moon's normal scrap list. If a moon's normal scrap doesn't include one, the mod adds one on top. Moons that spawn scrap the usual way have at least one each time you land, unless the mod can't find anywhere to put it. The Company doesn't have any.
## How to use it
1. Carry it to an idle robot's bench at the Company. You need both hands.
2. Press **E** to put it down. Repair is its only project.
3. The repair finishes on the next deadline day. If you start on a deadline day, it finishes on the one after. Each repair gives you one robot, with the Broken robot's colour and a random name.
## How it works with other things
- **Your robots:** each new robot can do one more research or making job at a time. Every repair needs one Broken robot, however many robots you have.
- **[Hoarding Exoskeleton](Item-Hoarding-Exoskeleton.md):** it makes a Broken robot feel lighter, but you still need both hands.
- **Colour:** its colour depends on an ID from the game. If it's loaded again, or you take it back from a bench, it gets a new ID and may change colour.

# Disarmed turret
@code TrapItems.cs:TrapItems.Tick TrapItems.cs:TrapItems.ItemFor TrapItems.cs:TrapItems.OnHost TrapItems.cs:TrapItems.Target TrapItems.cs:TrapItems.Reach UsableItems.cs:UsableItems.SpawnScrapByName TrapItems.cs:TrapItems.Place TrapItems.cs:TrapItems.SetDownNow
## What it does
It's a turret you've packed up. You can use it to research the [Turret SMG](Item-Turret-SMG.md), sell it, or set it back down somewhere else. It can't shoot while it's packed up.
## How to get it
1. Switch off a turret with a [Trap Jammer](Item-Trap-Jammer.md), or its code on the ship's terminal.
2. Look at it from within 3 m, with nothing in the way.
3. Hold your interact key (**E** by default) for 1.5 seconds. The turret is replaced by this item.

The host's game checks that the turret is still off, and that you're alive and within 5 m. You can't do this at the Company. If one object holds more than one trap, you can't pack it up.
## How to use it
Carry it to a bench at the Company with both hands.

**Set it back down.** Hold it on a moon (not in the ship, not at the Company) and hold the interact key (`E`): the turret goes down at your feet, facing where you look. It stays switched off for `SetDownDelay` seconds (default 10) so everyone can clear out, then switches on. Once it's on, it works like the game's own turrets: **it shoots players too.** Pack it up again later (switch it off first) and you get the same item back, worth the same.
## How it works with other things
- **[Trap Jammer](Item-Trap-Jammer.md):** it only switches traps off for a while. If the turret switches back on before you finish, you can't pack it up.
- **[Hoarding Exoskeleton](Item-Hoarding-Exoskeleton.md):** it makes this feel lighter, but you still need both hands.
## Finding it
Find a turret on a moon, switch it off and pack it up. These numbers don't cover where turrets appear.

# Disarmed landmine
@code TrapItems.cs:TrapItems.Tick TrapItems.cs:TrapItems.ItemFor TrapItems.cs:TrapItems.OnHost TrapItems.cs:TrapItems.Target TrapItems.cs:TrapItems.Reach UsableItems.cs:UsableItems.SpawnScrapByName TrapItems.cs:TrapItems.Place TrapItems.cs:TrapItems.SetDownNow
## What it does
It's a landmine you've packed up. You can use it to research the [Portable Mine](Item-Portable-Mine.md), and then the [Frag Grenade](Item-Frag-Grenade.md). You can sell it instead, or set it back down somewhere else. It can't explode while it's packed up.
## How to get it
1. Switch off a landmine with a [Trap Jammer](Item-Trap-Jammer.md), or its code on the ship's terminal.
2. Look at it from within 3 m, with nothing in the way.
3. Hold your interact key (**E** by default) for 1.5 seconds. The landmine is replaced by this item.

The host's game checks that the landmine is still off and hasn't exploded, and that you're alive and within 5 m. You can't do this at the Company, or with a Portable Mine. If one object holds more than one trap, you can't pack it up.
## How to use it
Carry it to a bench at the Company with both hands. Unlock Portable Mine before using one to unlock the Frag Grenade.

**Set it back down.** Hold it on a moon (not in the ship, not at the Company) and hold the interact key (`E`): the landmine goes down at your feet, facing where you look. It stays switched off for `SetDownDelay` seconds (default 10) so everyone can clear out, then switches on. Once it's on, monsters set it off as well as players (like a Portable Mine), so **watch your step.** Pack it up again later (switch it off first) and you get the same item back, worth the same.
## How it works with other things
- **[Trap Jammer](Item-Trap-Jammer.md):** it only switches traps off for a while. If the landmine switches back on before you finish, you can't pack it up. Move away before that happens.
- **[Portable Mine](Item-Portable-Mine.md):** you can't pack one up to get another Disarmed landmine.
- **[Hoarding Exoskeleton](Item-Hoarding-Exoskeleton.md):** it makes this feel lighter, but you still need both hands.
## Finding it
Find a landmine on a moon, switch it off and pack it up. These numbers don't cover where landmines appear.
