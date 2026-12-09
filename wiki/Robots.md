# Robots

> **Spoilers:** this page explains how everything works.

You start with one robot, in the original `factory` colour (the host can start new games with more: `StartingRobots` in [Settings](Settings.md)). Each extra robot lets you do one more job at a time. The mod doesn't limit how many you can have.

**Item pages:** [Broken robot](Item-Broken-robot.md).

## Finding Broken robots
**Moons that spawn scrap the usual way have at least one Broken robot each time you land.** That includes modded moons, but not the Company.

1. The game places the moon's scrap as usual. A Broken robot has a spawn weight of **8**, so there can be more than one. See [Research](Research.md) for what spawn weight means.
2. **One of them is moved near the main entrance**, so players are likely to find it. It goes to one of the facility's scrap spots 4 to 30 m inside, measured along the path you'd walk from the door, chosen at random from the nearest five. If it can, it avoids spots with an exact place, such as shelves and cupboards. If no spot is that close, it goes to one of the nearest three. If there are no scrap spots, it goes where enemies walk, 4 to 30 m from the door.
3. **The others stay where the game put them**, anywhere scrap can spawn. The user's rule (2026-12-05): "only one needs to spawn close, and 4-30m is fine. The rest can spawn anywhere."
4. **In the mines, none stay in the first room** (the one above the elevator), even ones the game put there: each is moved to a scrap spot below, in the same way. Spots are measured from the bottom of the elevator. The user's answer (2026-12-08).
5. If the game didn't place one, the host's game adds one, near the main entrance in the same way. If it can't find a place there, it goes in one of the moon's scrap spots, unused ones first, or where enemies walk. If there's nowhere to put it, it isn't added.

The extra robot gets a random value from 120 to 219. This is multiplied by the game's current scrap multiplier, then rounded down. The result depends on the game. A note in the code says Broken robots are usually worth about 48 to 88 credits. The extra one is added to the moon's scrap total.

Broken robots are conductive metal, weigh about 45 lb and need both hands.

**Turning it off:** the host can turn off `Broken robot` or `Robot repair` in [Settings](Settings.md). Either one stops the extra robot. Turning off `Broken robot` also stops them spawning as normal scrap.

## Repairing one
1. Carry the Broken robot to an idle robot's bench.
2. Press **E** to put it down. Its only project is robot repair.
3. On the deadline day, the repair is finished. If you start on the deadline day, it's finished on the next one.
4. Walk up to the robot that did the repair and press **E** to confirm it. You get the new robot then.

Each repair takes one Broken robot, however many robots you already have. The new robot gets a random name. Its colour is the one the Broken robot had when you put it on the bench.

A Broken robot's colour depends on its network ID, which the game gives it. It's never `factory`. If the item is loaded again, or you take it back off a bench, it gets a new ID and **can change colour**.

## Names
A random name has three letters, a dash and three numbers. It has at least one vowel (A, E, I, O or U) and at least one other letter.

You can type a name or get a new random one from the bench menu. Names can have up to 36 unaccented letters, numbers, spaces and punctuation marks. A blank name becomes a random one.

## What robots do
![A robot at its bench, working on a Dust pan](https://raw.githubusercontent.com/9-7-8/company-rnd/master/docs/wiki-images/robot-working.jpg)

*Bench: [Metal Table](https://sketchfab.com/3d-models/metal-table-fbx-1k-10mb-f14cee677b8449dabb1b3cdd887afed1) by Combinators. Robot: [Robot M.A.N.U.L.](https://sketchfab.com/3d-models/robot-manul-9e95bc80bfa643d8b890cfa4f83e8b3d) by Andrei Milin. Both are [CC BY 4.0](https://creativecommons.org/licenses/by/4.0/), and were changed for this mod.*

| When | What you see |
|---|---|
| It has no job | It sleeps, but still turns its head to watch players |
| It's researching or making gear | It works at its bench |
| You open its bench menu, and it isn't researching | It waves |
| It finished a research that hasn't been confirmed | It stands idle and waves you over now and then. Walk up to it and press **E**. |
| Someone confirms its research, or it finishes making gear while you're at the Company | It celebrates |

- **While it's researching,** it only watches players within 3 m. They can be up to 70 degrees to either side.
- **At any other time,** including while making gear, it watches players within 25 m. They can be up to 90 degrees to either side.
- It watches the closest living player it can.
- Each robot moves at its own speed, from 0.92 to 1.08 times normal. Robots also start their sleeping and working animations at different points. Both depend on the robot's name, so renaming one can change them.

### Good to know
- **There's no limit in the mod on how many robots you can have.** Each repair needs one Broken robot, and each robot adds a station at the Company.
- **Nothing in the mod's code can hurt, steal or stop a robot.** They don't have health, and the mod doesn't make them something enemies can attack. You can't lose one by leaving it there, or by being fired.
- **Their work carries on when nobody's at the Company.** The host's game checks the dates while that save is running. No real time passes while the game is closed. You only see the robots and their stations at the Company.
- **You need to go there to give them a new research job, and to confirm finished research.** A robot with finished research waits until it's confirmed before it can start another job. Making gear repeats by itself, and finished gear stays on the bench until someone takes it.
- **Names, colours, watching, waving, sleeping and celebrating are only for show.** A robot's name can also change how fast its animations play. None of these make it do its job faster.

## Where stations stand
A station is one robot and its bench. The mod looks for a spot for the first one in this order:
1. The spot it last saved in `BepInEx/config/CompanyRnD.spot.v3.json`. Every save on that computer shares this spot.
2. Clear floor near the selling desk, as close as it can get to where the ship lands.
3. The ground in front of the ship's door, or against a wall further out if it finds one. The ship has to have landed for this one.

Each save also remembers where its stations are. New stations join a row to the **left** of the first placed one, 1.15 m apart.

### Moving a station
1. Look at its bench with empty hands and press **B**. You can also choose to move it from the bench menu.
2. Look where you want it to go.
3. Press **R** to turn it 45 degrees.
4. Press **B** or left-click to place it, or **Tab** or **Esc** to cancel.

If you're less than 0.9 m from a free space beside another station, it snaps into that space and faces the same way. You can only move stations at the Company. If `AnyoneCanUse` is off, only the host can do it.

## Colours
There are **164 built-in colours**, including `factory`. Each one is painted the first time it's needed, so a robot can take a moment to change.

**Every built-in colour:** `2026`, `acidgreen-darkpurple`, `alien-gross-frutiger-blue`, `amber-violet-graphite`, `azure-crimson-apricot`, `baby-blue-sunset-orange`, `ball-blue-neon-yellow`, `ball-pit-vomit`, `banana-brick-cyan`, `beige-olive-crimson`, `black-blue-pink`, `black-burgundy-white`, `black-crimson-white-steel`, `black-vibe-purple-white`, `black-violet-white-lime`, `blue-charcoal-white`, `blue-darkgreen-neon`, `blue-graphite-white`, `blue-green-1`, `blue-green-lightblue-darkblue`, `blue-pink`, `blue-pink-green`, `blue-pink-white-1`, `blueprint`, `bordo-green-cream`, `bright-yellow-royal-blue`, `bubblegum`, `burgundy-cyan-pink`, `cafe-concept`, `candy`, `cherry`, `cherry-almond-seafoam`, `chrome`, `claw-machine`, `clustr-studio`, `cobalt-citron`, `columbia-olivine-vandyke`, `combination`, `company-yellow`, `copper`, `coral-petrol-citron`, `coral-reef`, `cotton-candy-slushie`, `cotton-cherry-maroon-noir`, `court-green-purple`, `cream-gold-bordeaux`, `cream-lightblue-red`, `cream-olive-brown`, `cyber-glow`, `cyber-punch`, `darkred-blackolive-platinum`, `deep-lilac-tea-green`, `dmc-navy-grape-red`, `electric-lime-magenta`, `electronic-eclipse`, `extra-life`, `factory`, `fig-green-apricot`, `fire-engine`, `fizzy-drink`, `forest-ranger`, `frog`, `fruit`, `fuchsia-lime`, `fuzzy-carpet`, `game-over`, `ghost`, `ghost-white-aureolin`, `gilded`, `gold-color-palettes`, `grapefruit-raspberry`, `graphite-vanilla-mint`, `green-grey`, `green-grey-blue`, `green-purple-white`, `greys-pink`, `gunmetal`, `icy-blue-berry-red`, `insert-25c`, `kidcote-ball-pit`, `lavanda-amarillo`, `lavender-haze`, `lazer-maze`, `lemon-bloom`, `lemon-cherry-olive`, `lilac-yellow-graphite`, `lime`, `lime-cream-orange`, `lime-mint-red`, `lime-yellow-darkgreen`, `magenta-yellow-green`, `maroon-black-white`, `midnight`, `mint-condition`, `mint-purple-black`, `mint-teal-white`, `modern-contrast`, `muted-monarch`, `navy-orchid-lime`, `navy-violet-mint`, `neon-hearts`, `neon-venom-graphite`, `night-sky-foxglove`, `orangered-lime-black`, `orchid-plum-ochre-tansy-burnt`, `pantone-aquatic-sunshine`, `pantone-beach-coral-lemonade`, `pantone-spinach-placid-merlot`, `pantone-whispy-blood-butter`, `penny-arcade`, `petal-bubblegum-tech`, `pink-cream-brown`, `pink-green-blue`, `pink-green-white`, `pink-navy-gold`, `pink-petals-soothing-green`, `pink-yellow-blue`, `pizza-time`, `polybius`, `porcelain`, `preto-branco-cinza-laranja`, `pup`, `purple-lime-pink`, `purple-mauve-ice`, `rainbow`, `red-crayola-gunmetal`, `red-white`, `retro-arcade`, `rosa-granny-crimson`, `rose-purple-yellow`, `roycroft-siberian-coco`, `ruby-natural-sunny`, `rust-bucket`, `rust-tan-navy`, `sage-blossom-teal`, `satin-byzantium-wisteria`, `shimery-orchid`, `skee-ball`, `snake-scales`, `sophisticated-lemon-ivory-charcoal`, `space-cadet-alice-gold`, `sticky-sour`, `strawberry`, `sugar-rush`, `tea-jungle-violet`, `teal-beige`, `teal-cotton-candy`, `teal-peach-pink`, `teal-pink-yellow`, `teal-purple-gold`, `teal-red-cream`, `tech-noir`, `technical-difficulties`, `ticket-muncher`, `turquoise-black-gold`, `vaporwave-sunset`, `violet`, `waka-waka-waka`, `wasabi-lemon-plum`, `white-olive-maroon`, `white-orange-scarlet`, `white-violet-lime`, `winners-dont-do-drugs`, `wisteria-sunglow-purple`.

### Make one with colour codes
Make a file called `colours.json` in `BepInEx/config/CompanyRnD/`. If that folder doesn't exist, make it first. Then restart the game.

```json
[
  { "name": "my-robot", "body": "#32396f", "accent": "#ca9cbc", "metal": "#9e6795", "metallic": 0.6 }
]
```

| Field | What it does |
|---|---|
| `name` | Names the colour. You must include this. It's changed to lower case, and replaces any colour that already has that name. |
| `body` | Colours the main panels |
| `accent` | Colours the trim |
| `metal` | Colours the frame and joints |
| `metallic` | Sets how metallic the frame looks, from 0 to 1. It only works if you also set `metal`. |

If you leave out `body`, `accent` or `metal`, that part keeps its original colour. Each one can be:
- a colour code with six digits, such as `#32396f`
- `DARK:0.4`, which darkens the original paint and takes out most of its colour. Lower numbers are darker.
- `RAINBOW`, for a rainbow

The mod skips a colour if it can't read one of these values, and adds a warning to the log. If it can't read the file at all, it skips the rest of that file.

Mod authors can use the same format. Put a file called `CompanyRnD.colours.json` anywhere in your plugin folder.

### Paint your own
Put a PNG in `BepInEx/config/CompanyRnD/colours/`, then restart the game. The file name becomes the colour's name, in lower case. Your picture replaces the robot's **whole** colour texture, so use the original's layout. The original is 1024 x 1024, but other sizes work if the layout is the same.

Colours load in this order: built-in ones, your `colours.json`, other mods' files, then PNGs. If two have the same name, the later one wins.

**Everyone in the lobby should use the same colour files.** If they don't, players can see different colours on the same Broken robot. If a player doesn't have a robot's colour, they see `factory`.
