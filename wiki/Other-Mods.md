# Other mods

> **Spoilers:** this page explains how everything works.

## The short version
- **All modded scrap can be researched.** Each piece feeds at least one project that never runs out, unless the settings have turned them all off.
- **Scrap from 16 mods has hand-picked tags.** See [Modded scrap list](Modded-Scrap-List.md).
- **Modded moons** appear on `RND MOONS` automatically, if they're in the game's list of moons and have a scrap list.
- The mod's README says it's tested alongside More Company and Lategame Upgrades. Multiplayer still hasn't been fully tested.
- The README also says large modpacks may have rough edges. Please report any problems.

## How scrap is matched
### Step 1: names
If a recipe lists the item by name, the item works in that recipe. Capital letters, spaces and punctuation don't matter.

### Step 2: tags
The mod also looks for the item's tags. **It uses the first of these sources that has any:**
1. `CompanyRnD.json` files and the `ExtraTags` setting. Tags from all of these are added together.
2. The hand-picked tags on [Modded scrap list](Modded-Scrap-List.md).
3. Guesses from the item's name. The words are listed below.

If you add tags to an item, they **replace** its hand-picked or guessed ones. They don't change which recipes list the item by name. [Research](Research.md) shows what each tag is for.

### Step 3: the closest match
If the first two steps don't give the scrap a project that never runs out, the mod finds its closest vanilla match. The scrap then also works in every recipe that's turned on and **lists that vanilla item by name**. It doesn't get the vanilla item's tags.

The mod only considers vanilla scrap listed by name for a project that's turned on and never runs out. **Apparatus**, **Shotgun** and **Kitchen knife** are never considered.

The mod gives each vanilla item a score:

| What it compares | Points |
|---|---|
| Words in the names | Up to 3000 |
| Groups of three letters or numbers in the names | Up to 1000 |
| Whether both or neither are conductive metal | 300 if they match |
| Whether both or neither are two-handed | 200 if they match |

To compare words, or groups of three, the mod uses **2 x the number they share / the total number in both names**. This gives a number from 0 to 1. It's multiplied by 1000 and rounded down. For words, that result is then multiplied by 3. Repeated words or groups only count once. Groups of three ignore spaces and punctuation.

The highest score wins. If there's a tie, the mod turns each pair of names into a fixed number (using FNV-1a) and picks the lowest. If that's a tie too, it goes by the names' character order. This is designed to give the same result on every computer with the same items, tags and host settings.

If no vanilla item can be considered, the scrap works for the first project in the mod's list that's turned on and never runs out. This can't be robot repair.

#### How names are split into words
- Names are split at spaces and punctuation, and where a capital letter follows a small one. For example, `GoldenGoblet` is two words.
- If a word has more than three letters, an `s` at the end is removed. This doesn't happen if it ends in `ss`.
- These words are ignored: `a`, `an`, `and`, `big`, `fancy`, `large`, `of`, `old`, `small`, `the`, `type`, `v`.

## Words used for guesses
An item gets every tag it matches from both tables. These guesses won't always be right.

### Anywhere in the name
The mod removes spaces and punctuation, then looks for these anywhere in the name. They can match **part of a word**. This works for any item, not just scrap.

| Tag | Looks for |
|---|---|
| `air` | dryer, fan, blower, thruster, jetpack, balloon |
| `metal` | metal, steel, iron, sheet, sign, bolt, axle, pipe, wrench, girder |
| `soft` | cushion, pillow, plush, fumo, nesoberi, paper, towel, sock, blanket |
| `disguise` | mask, costume, wig, comedy, tragedy, disguise |
| `light` | lamp, lantern, bulb, flashlight, candle, torch |
| `navigation` | compass, map, wheel, globe, sextant |
| `optics` | magnif, lens, binocular, telescope, spyglass, glasses |
| `floaty` | duck, float, buoy, raft, inflat, pool |
| `electronic` | remote, radio, phone, circuit, chip, battery, console, controller |
| `noisy` | horn, bell, whistle, siren, drum, speaker, cymbal |
| `explosive` | egg, grenade, bomb, dynamite, nuke, mine, explosive, tnt, firework |
| `chemical` | flask, chemical, jug, vial, potion, beaker, bottle |

### Whole words
These only work for scrap, and have to match a whole word. For example, "bear" doesn't match `ear`.

| Tag | Looks for |
|---|---|
| `soft` | suku, teddy |
| `digging` | shovel, spade, rake, broom, dustpan, trowel, pickaxe, hoe, bucket |
| `blade` | knife, blade, sword, dagger, scissor, axe, saw, razor, cleaver, fork, tooth, teeth, fang, claw |
| `lighting` | lamp, lantern, bulb, candle, torch, lighter, neon, flashlight |
| `speech` | phone, telephone, radio, microphone, walkie, antenna, intercom, ear, tongue |
| `music` | guitar, piano, violin, trumpet, record, vinyl, cassette, drum, bell, speaker, flute, music, boombox |
| `engine` | engine, motor, turbine, fuel, gasoline, rocket, propeller, fan, train, car |
| `climbing` | ladder, rope, stair, chair, stool, axle, pole, hook, chain |
| `lock` | key, lock, padlock, safe, puzzle, cube, gift, present, chest, wallet |
| `medicine` | pill, medicine, syringe, drug, inhaler, perfume, candy, soda, coffee, chocolate, cigarette, heart |
| `signal` | radar, clock, watch, computer, monitor, television, tv, camera, satellite, keyboard, laptop |
| `paint` | paint, painting, brush, crayon, marker, pencil, pen, ink, poster, picture, toothpaste |
| `garden` | plant, flower, seed, pot, vase, mug, cup, bottle, kettle, teapot, goblet, jar |
| `thrown` | ball, flashbang, baseball, basketball, football, frisbee, dart, rock, stone |
| `precious` | gold, golden, silver, diamond, ruby, emerald, crystal, gem, ring, necklace, crown, coin, trophy, jewel |
| `gun` | gun, shotgun, pistol, revolver, rifle, musket, bullet, ammo, shell, cannon |

## For players: ExtraTags
You can add tags with `ExtraTags`. See [Settings](Settings.md) for where to find the file. For example:

```
ExtraTags = Golden Spoon=metal; Leaf Blower=air,noisy
```

- Put a semicolon between items, and a comma between tags.
- In item names, capital letters, spaces and punctuation don't matter. In tags, capital letters don't matter, and neither do spaces at the start or end.
- Restart the game after you change it.
- **Everyone in the lobby should use the same tags.** The host's game uses its own tags to check each project. If yours are different, it can refuse a project your game offers.

## For mod authors: CompanyRnD.json
To choose what your scrap is used for, put a file called `CompanyRnD.json` anywhere in your plugin folder:

```json
{
  "items": {
    "Golden Spoon": ["metal"],
    "Leaf Blower": ["air", "noisy"]
  }
}
```

- `items` gives each item a **list** of tags. Use the item's name from the game (`itemName`). It has to be a list, even if there's only one tag.
- You can use any tag on [Research](Research.md).
- Other tags don't match any recipe. They still count as tags, so the mod won't use its hand-picked tags or guesses. The scrap can still get a closest match.
- An empty list doesn't count as having tags, so the mod tries the next source.
- The mod reads these files when the game starts. It looks through the whole plugins folder, and adds together tags for the same item.
- **Check that your JSON is valid.** If the mod can't read a file, it stops there, so any files it hadn't reached yet aren't loaded. It adds a warning to the log.
- Everyone in the lobby should have the same files.

You can also add robot colours, using a different file. See [Robots](Robots.md).

## For mod authors: the gear list
Other mods can use `CompanyRnD.Api`, a public class that only reads information. Call it on the host after a save has loaded. A note in the code says its names and parameters won't change, so it's safe to find them by reflection.

| Method | What it returns |
|---|---|
| `string[] GetCarriedGear(bool includeLocked)` | The item names of gear and weapons that players carry and that are turned on. This can include the game's own items, such as the Shotgun. Use `true` to include locked gear. It doesn't include robots, wearable gear, kits, vanilla upgrades or (stock) items. |
| `int GetPrice(string itemName)` | What `CRD STORE` charges for that gear, or would charge if it were unlocked. It returns 0 for anything else, including gear that's turned off. |
| `bool HasCharge(string itemName)` | `false` for this mod's gear whose battery bar shows its wait between uses. `true` for battery guns and everything else. |

`GetPrice` and `HasCharge` need the exact item name, including capital letters and spaces.
