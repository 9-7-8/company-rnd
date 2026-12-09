"""Makes the wiki's item pages from the mod's source code and default settings. It never posts anything.

    python -I tools/wiki_items.py build      writes wiki/Item-*.md, wiki/All-Items.md, wiki/Planning-Your-Research.md, the items in wiki/pages.json, and tools/wiki_items.json
    python -I tools/wiki_items.py check      writes nothing, and fails if any of those are out of date (or the moon data is missing)
    python -I tools/wiki_items.py approve <File.cs:Class.Method>...      after a formula changes, and you've updated the Python to match

Add  --root <folder>  to use a copy of the repo (it needs src/CompanyRnD, tools and wiki).

Where things come from:
- Names, recipes, tags, prices, what's needed first, caps, waits, batteries and the default settings are read from the C#.
- Formulas can't be read, so they're written again below. @src names the C# each one copies. tools/wiki_items_formulas.json
  has a hash of that C# (without comments or spacing). If the C# changes, this script stops until the Python is checked and
  the new C# is approved. The @code lines in the text file do the same for numbers in handwritten text.
- tools/wiki_items_text.md has all the handwritten text. Building never changes it.
- tools/wiki_planning_text.md is Planning-Your-Research without its tables, which are made here.
- tools/wiki_page_code.json lists the C# that the other handwritten pages describe. It's hashed in the same way.
- tools/wiki_coverage.json lists every setting, terminal page and message, and the page that explains it. check compares
  it with the code. Keep it up to date by hand.
- tools/wiki_moons.json has each moon's scrap, from the game. It isn't made here. Without it, "Best moons" is left out.
- tools/wiki_items.json is made here: every number in the tables, so it can be compared with the real game.

Numbers: the game mostly uses 32-bit numbers. F() rounds to one wherever the C# stores, passes or returns a float.
"""
import decimal, hashlib, importlib.util, json, math, os, re, struct, sys
sys.dont_write_bytecode = True
sys.stdout.reconfigure(encoding="utf-8")
args = sys.argv[1:]
ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
if "--root" in args:
    i = args.index("--root")
    if i + 1 >= len(args): sys.exit("--root needs a folder")
    ROOT = os.path.abspath(args[i + 1]); del args[i:i + 2]
CODE, TOOLS, WIKI = os.path.join(ROOT, "src", "CompanyRnD"), os.path.join(ROOT, "tools"), os.path.join(ROOT, "wiki")
MOONS, HASHES, TEXT, OUT, COVERAGE, PLANNING, PAGE_CODE = (os.path.join(TOOLS, f) for f in ("wiki_moons.json", "wiki_items_formulas.json", "wiki_items_text.md", "wiki_items.json",
                                                                                          "wiki_coverage.json", "wiki_planning_text.md", "wiki_page_code.json"))
SPOILER = "> **Spoilers:** this page explains how everything works."
TOP = 10   # the last level in the tables (or the cap, if that's the next one)


class Stop(Exception):
    """Something has to be fixed by a person first. The message says what."""


# ---------------- reading the C# ----------------
def clean(text):
    """C# without comments. Text in quotes is left alone."""
    out, i, n = [], 0, len(text)
    while i < n:
        c = text[i]
        if text.startswith("//", i): i = text.find("\n", i) if "\n" in text[i:] else n
        elif text.startswith("/*", i):
            end = text.find("*/", i)
            if end < 0: break
            i = end + 2
        elif c == '"':
            j = i + 1
            while j < n and text[j] != '"' and text[j] != "\n": j += 2 if text[j] == "\\" else 1
            out.append(text[i:j + 1]); i = j + 1
        elif c == "'" and (m := re.compile(r"'(\\.[^']*|[^\\'])'").match(text, i)): out.append(m[0]); i = m.end()
        else: out.append(c); i += 1
    return "".join(out)


def code_files():
    """{file name: path} for every .cs file under src/CompanyRnD. Files sit in folders by topic, but names are unique, so
    "Research.cs" is enough to find one. A big class is split into partial files called <Class>.<Part>.cs
    (Research.Requests.cs): those count as part of <Class>.cs here, so names like "Research.cs:Research.Handle" keep working."""
    found = {}
    for top, dirs, files in os.walk(CODE):
        dirs[:] = [d for d in dirs if d not in ("bin", "obj")]
        for f in files:
            if not f.endswith(".cs"): continue
            if f in found: raise Stop(f"two files in src/CompanyRnD are called {f}")
            found[f] = os.path.join(top, f)
    return found


def families():
    """{"Research.cs": [paths of Research.cs, Research.Requests.cs, ...]}: each file with its partial parts."""
    out = {}
    for f, path in sorted(code_files().items(), key=lambda x: (x[0].split(".")[0], x[0].count("."), x[0])):
        out.setdefault(f.split(".")[0] + ".cs", []).append(path)
    return out


cache = {}
def cs(name):
    if name not in cache:
        paths = families().get(name)
        if not paths or not os.path.basename(paths[0]) == name: raise Stop(f"{name} isn't in src/CompanyRnD")
        cache[name] = "\n".join(clean(open(p, encoding="utf-8-sig").read()) for p in paths)
    return cache[name]


def closing(text, at):
    """Where the bracket at this place closes. Brackets in quotes don't count."""
    pairs = {"(": ")", "{": "}", "[": "]"}
    depth, i = 0, at
    while i < len(text):
        c = text[i]
        if c == '"':
            i += 1
            while i < len(text) and text[i] != '"': i += 2 if text[i] == "\\" else 1
        elif c == "'" and (m := re.compile(r"'(\\.[^']*|[^\\'])'").match(text, i)): i = m.end() - 1
        elif c in pairs: depth += 1
        elif c in pairs.values():
            depth -= 1
            if depth == 0: return i
        i += 1
    raise Stop("a bracket in the C# never closes")


def statement_end(text, at):
    """The ; that ends what starts here."""
    i = at
    while i < len(text):
        if text[i] == '"':
            i += 1
            while text[i] != '"': i += 2 if text[i] == "\\" else 1
        elif text[i] in "({[": i = closing(text, i)
        elif text[i] == ";": return i
        i += 1
    raise Stop("a line in the C# never ends")


def source(spec):
    """The C# for "File.cs:Class.Method" (every overload), "File.cs:Class.field", or "gear:<id>" (that gear's description formula)."""
    if spec.startswith("gear:"): return gear_by_id(spec[5:])["describe"]
    file, name = spec.split(":")
    owner, member = name.split(".")
    text = cs(file)
    bodies = []
    for m in re.finditer(rf"\bclass {owner}\b", text):   # a partial class has one body per file
        start = text.index("{", m.end())
        bodies.append(text[start + 1:closing(text, start)])
    if not bodies: raise Stop(f"{spec}: there's no class {owner} in {file}")
    body = "\n".join(bodies)
    found = []
    # a member starts a line, or comes after ; { } or an attribute
    for m in re.finditer(rf"(?:^|[;{{}}\]])[ \t]*((?:[\w<>\[\],.?()]+[ \t]+)+){member}\b[ \t]*(?=[(={{;]|=>)", body, re.M):
        if re.match(r"(return|else|new|await|throw|yield|case|in|out|ref)\b", m[1]): continue
        i = m.end()
        if body[i] == "(" :
            i = closing(body, i) + 1
            rest = re.compile(r"\s*(=>|\{)").match(body, i)
            if not rest: continue   # a call, not the method itself
            end = statement_end(body, rest.end()) if rest[1] == "=>" else closing(body, rest.end() - 1)
        elif body[i] == "{": end = closing(body, i)
        else: end = statement_end(body, i)
        found.append(body[m.start(1):end + 1])
    if not found: raise Stop(f"{spec}: can't find it in the C#")
    return "\n".join(found)


def number(spec, pattern):
    """One number, read from a piece of C#."""
    m = re.search(pattern, source(spec) if ":" in spec else cs(spec), re.S)
    if not m: raise Stop(f"{spec}: can't find the number this pattern looks for: {pattern}")
    return float(m[1])


def squeeze(text):
    """Takes out spacing, but not inside quotes."""
    return "".join(x if x[:1] == '"' else re.sub(r"\s+", "", x) for x in re.split(r'("(?:\\.|[^"\\\n])*")', text))
def digest(spec): return hashlib.sha256(squeeze(source(spec)).encode()).hexdigest()


# ---------------- the items, from the C# ----------------
def quoted(text): return re.findall(r'"([^"]*)"', text)
def const(file, name):
    m = re.search(rf'\b{name} = "([^"]*)"', cs(file))
    if not m: raise Stop(f"{file}: there's no text called {name}")
    return m[1]


def load_kinds():
    text = cs("Specimens.cs")
    found = [dict(key=m[1], name=m[2], big="Big = true" in m[3], enemy=quoted(m[4]))
             for m in re.finditer(r'new Kind \{ Key = "(\w+)", Name = "([^"]+)",([^{}]*?)Enemy = new\[\] \{([^}]*)\}', text)]
    if len(found) != text.count("new Kind {"): raise Stop("Specimens.cs: some specimens couldn't be read")
    if "Big ? $\"{Name} tissue sample\" : $\"{Name} specimen\"" not in text: raise Stop("Specimens.cs: specimens are named differently now")
    for k in found: k["item"] = f"{k['name']} {'tissue sample' if k['big'] else 'specimen'}"
    return found


def names(text):
    """Item names in a C# list: in quotes, or the mod's own constants."""
    out = []
    for t in re.findall(r'"[^"]*"|Specimens\.ItemOf\("\w+"\)|\b[A-Z]\w+\.\w+\b', text):
        if t[0] == '"': out.append(t[1:-1])
        elif t.startswith("Specimens."): out.append(next(k["item"] for k in KINDS if k["key"] == quoted(t)[0]))
        else: out.append(const(t.split(".")[0] + ".cs", t.split(".")[1]))
    return out


FIELDS = {"Id", "Name", "Effect", "Items", "Tags", "BasePrice", "MaxEffect", "DescribeLevel", "Look", "Tint", "Battery", "SpawnItem", "SpawnExtra",
          "SpawnExtraCount", "Requires", "Cooldown", "Model", "Hold", "ModelTurn", "ModelFrom", "ModelPart"}


def split_top(text):
    """Splits at commas that aren't inside brackets or quotes."""
    out, start, i = [], 0, 0
    while i < len(text):
        if text[i] == '"':
            i += 1
            while text[i] != '"': i += 2 if text[i] == "\\" else 1
        elif text[i] in "({[": i = closing(text, i)
        elif text[i] == ",": out.append(text[start:i].strip()); start = i + 1
        i += 1
    return [x for x in out + [text[start:].strip()] if x]


def weapon_consts():
    """WeaponResearch.cs: the two calibration points (5he). Buyable Shotgun Plus's own settings file can change the last two in
    the game; the wiki uses its defaults."""
    t = cs("WeaponResearch.cs")
    def get(name):
        m = re.search(rf"\b{name} = ([\d.]+)f?", t)
        if not m: raise Stop(f"WeaponResearch.cs: {name} has moved")
        return float(m[1])
    return {k: get(k) for k in ("ShovelDamage", "ShovelSeconds", "ShotgunDamage", "ShotgunSeconds", "ShovelPrice", "ShotgunPrice", "ShellPrice")}


def weapon_price(damage, seconds):
    """@src WeaponResearch.cs:WeaponResearch.PriceOf WeaponResearch.cs:WeaponResearch.Curve"""
    c = weapon_consts()
    if seconds <= 0: return max(5, cs_round(damage * c["ShellPrice"] / c["ShotgunDamage"]))
    d1, d2 = F(c["ShovelDamage"] / c["ShovelSeconds"]), F(c["ShotgunDamage"] / c["ShotgunSeconds"])
    k = F(math.log(c["ShotgunPrice"] / c["ShovelPrice"]) / math.log(d2 / d1))
    a = F(c["ShovelPrice"] / d1 ** k)
    return max(5, cs_round(a * F(damage / seconds) ** k))


def cs_round(x):
    """Mathf.RoundToInt: an exact half goes to the even number."""
    return int(decimal.Decimal(repr(float(x))).quantize(decimal.Decimal(1), rounding=decimal.ROUND_HALF_EVEN))


def weapon_defs():
    """The game's own weapons from WeaponResearch.All (From == null): the catalog adds them with VanillaDef("id")."""
    t = cs("WeaponResearch.cs")
    m = re.search(r"List<Weapon> All = new List<Weapon>\s*\{", t)
    if not m: raise Stop("WeaponResearch.cs: the weapon list has moved")
    out = {}
    for entry in split_top(t[m.end():closing(t, m.end() - 1)]):
        if not entry.startswith("new Weapon {"): continue
        f = {}
        for part in split_top(entry[entry.index("{") + 1:closing(entry, entry.index("{"))]):
            k, v = part.split("=", 1); f[k.strip()] = v.strip()
        if "From" in f: continue
        out[quoted(f["Id"])[0]] = f
    return out


def load_gear():
    text = cs("Catalog.cs")
    m = re.search(r"List<GearDef> Gear = new List<GearDef>\s*\{", text)
    if not m: raise Stop("Catalog.cs: the gear list has moved")
    out = []
    weapons = None
    for entry in split_top(text[m.end():closing(text, m.end() - 1)]):
        if entry.startswith("WeaponResearch.VanillaDef("):
            weapons = weapons or weapon_defs()
            f = weapons[quoted(entry)[0]]
            c = weapon_consts()
            num = lambda v: c[v] if v in c else float(v.rstrip("f"))
            dmg, sec = num(f["Damage"]), num(f["Seconds"])
            g = dict(id=quoted(f["Id"])[0], name=quoted(f["Name"])[0], vanilla=None, tags=quoted(f.get("Tags", "")), items=names(f.get("Items", "")), effect=quoted(f["Effect"])[0],
                     describe=None, price=weapon_price(dmg, sec), max=1, requires=quoted(f["Requires"])[0] if "Requires" in f else None, battery=0.0, cooldown=DEFAULT_WAIT,
                     look=False, spawn=quoted(f["ItemNames"])[0], extra=0)
            g["tracks"] = all_tracks(g); out.append(g)
            continue
        if entry.startswith("V("):
            a = split_top(entry[2:closing(entry, 1)])
            if len(a) != 7: raise Stop(f"Catalog.cs: can't read this vanilla upgrade: {entry[:60]}")
            item = quoted(a[1])[0]
            out.append(dict(id=quoted(a[0])[0], name=item + " upgrades", vanilla=item, tags=quoted(a[2]), items=[item] + names(a[3]), tracks=quoted(a[4]),
                            effect=quoted(a[5])[0], describe=a[6], price=0, max=0, requires=None, battery=0.0, cooldown=10.0, look=False, spawn=None, extra=0))
            continue
        if not entry.startswith("new GearDef {"): raise Stop(f"Catalog.cs: can't read this gear: {entry[:60]}")
        f = {}
        for part in split_top(entry[entry.index("{") + 1:closing(entry, entry.index("{"))]):
            k, v = part.split("=", 1); f[k.strip()] = v.strip()
        if set(f) - FIELDS: raise Stop(f"Catalog.cs: {f.get('Name')} uses something new: {', '.join(set(f) - FIELDS)}. Add it to tools/wiki_items.py.")
        n = lambda k, d: float(f[k].rstrip("f")) if k in f else d
        if f.get("BasePrice", "").startswith("WeaponResearch.PriceOf("):
            c = weapon_consts(); arg = f["BasePrice"][len("WeaponResearch.PriceOf("):-1].replace("WeaponResearch.", "").split(",")
            f["BasePrice"] = str(weapon_price(*(c[x.strip()] if x.strip() in c else float(x.strip().rstrip("f")) for x in arg)))
        g = dict(id=quoted(f["Id"])[0], name=names(f["Name"])[0], vanilla=None, tags=quoted(f.get("Tags", "")), items=names(f.get("Items", "")), effect=quoted(f["Effect"])[0],
                 describe=f["DescribeLevel"], price=int(n("BasePrice", 0)), max=int(n("MaxEffect", 0)), requires=quoted(f["Requires"])[0] if "Requires" in f else None,
                 battery=n("Battery", 0.0), cooldown=n("Cooldown", DEFAULT_WAIT), look="Look" in f, spawn=names(f["SpawnItem"])[0] if "SpawnItem" in f else None, extra=int(n("SpawnExtraCount", 0)))
        g["tracks"] = all_tracks(g); out.append(g)
    if len({g["id"] for g in out}) != len(out) or len(out) != len(re.findall(r'\bnew GearDef\s*\{\s*Id = "', text)) + len(re.findall(r'\bV\("v_', text)) + len(re.findall(r'\bWeaponResearch\.VanillaDef\(', text)): raise Stop("Catalog.cs: some gear couldn't be read")
    return out


def gear_by_id(i):
    for g in GEAR:
        if g["id"] == i: return g
    raise Stop(f"Catalog.cs: there's no gear called {i}")


def load_settings():
    """The default settings that change the tables."""
    plug, rules = cs("Plugin.cs") + "\n" + cs("Cfg.cs"), cs("Rules.cs")
    def get(text, pattern):
        m = re.search(pattern, text)
        if not m: raise Stop(f"a default setting has moved: {pattern}")
        return m[1]
    return dict(curve=float(get(plug, r'"CostCurveBase", ([\d.]+)f')), price=float(get(plug, r'"PriceMultiplier", ([\d.]+)f')),
                gain=float(get(rules, r'name \+ "Gain", ([\d.]+)f')), path_curve=float(get(rules, r'name \+ "CostCurve", ([\d.]+)f')), enabled=get(rules, r'"Enabled", (\w+)'),
                items_on=get(rules, r"ItemSection, name, (\w+)"), stock=get(plug, r'"BuyStockVersion", (\w+)'), extra_tags=get(plug, r'"ExtraTags", "([^"]*)"'),
                version=get(plug, r'Version = "([^"]+)"'), start_effect=int(get(cs("State.cs"), r"EffectLevel = (\d+)")), start_duration=int(get(cs("State.cs"), r"DurationLevel = (\d+)")),
                permanent=int(get(cs("Research.cs"), r"const int Permanent = (\d+)")))


# ---------------- numbers, as the game works them out ----------------
def F(x): return struct.unpack("f", struct.pack("f", x))[0]
def pow_(a, b): return F(math.pow(F(a), F(b)))            # Mathf.Pow
def round_int(x): return round(F(x))                      # Mathf.RoundToInt: an exact half goes to the even number, like Python
def floor_int(x): return math.floor(F(x))                 # Mathf.FloorToInt
def net(x, places, single=True):
    """C# text like {x:0.#}. A float is cut to 7 digits first, and a half rounds up."""
    d = decimal.Decimal(repr(x))
    if single: d = decimal.Context(prec=7, rounding=decimal.ROUND_HALF_UP).create_decimal(decimal.Decimal(x))
    s = format(d.quantize(decimal.Decimal(1).scaleb(-places), rounding=decimal.ROUND_HALF_UP), "f")
    return s.rstrip("0").rstrip(".") if "." in s else s


PYTHON = {}   # the C# each formula copies
def src(*specs):
    def add(fn):
        for s in specs: PYTHON.setdefault(s, []).append(fn.__name__)
        return fn
    return add


@src("Catalog.cs:Catalog.AllTracks", "Catalog.cs:Catalog.Has", "Catalog.cs:Catalog.V")
def all_tracks(g):
    if g["id"] == "robot": return ["repair"]
    if g["battery"] > 0: return ["effect", "cooldown"]
    if g["spawn"]: return ["effect", "yield"]
    if g["look"]: return ["effect", "duration", "yield", "cooldown"]
    return ["effect"]   # passive: permanent for the whole crew once researched (2026-12-05), so no duration path

@src("Rules.cs:Rules.ConfigTracks")
def paths(g): return [t for t in g["tracks"] if t != "repair" and not (t == "effect" and g["max"] == 1)]

@src("Rules.cs:Rules.Snap")
def snap(v): return F(round_int(v * 1000) / 1000)
@src("Rules.cs:Rules.Whole")
def whole(v): return floor_int(min(v, 1e6) + F(0.001))

@src("Rules.cs:Rules.Effect", "Rules.cs:Rules.Gain", "Rules.cs:Rules.On")
def effect(g, level):
    v = snap(1 + (max(1, level) - 1) * SET["gain"])
    return min(g["max"], v) if g["max"] > 0 else v

@src("Rules.cs:Rules.Steps")
def steps(level): return snap(level * SET["gain"])

@src("Research.cs:Research.CopiesNeeded", "Rules.cs:Rules.Curve", "Rules.cs:Rules.FromConfig")
def pieces(step):
    curve = SET["path_curve"] if SET["path_curve"] > 0 else SET["curve"]
    return max(1, round_int(min(1e6, pow_(max(1, curve), step - 1))))

@src("Research.cs:Research.CooldownFor")
def wait(g, level): return F(max(1.0, g["cooldown"] * pow_(0.7, steps(level))))

@src("Research.cs:Research.CanResearch")
def can_go_past(g, path, level):
    if path == "effect": return g["max"] == 0 or effect(g, level) < g["max"]
    if path == "duration": return bool(g["vanilla"]) or steps(level) < SET["permanent"]
    if path == "cooldown": return bool(g["vanilla"]) or g["battery"] > 0 or wait(g, level) > 1
    return True

@src("Research.cs:Research.Complete")
def step_for(path, level):
    """Which step takes you to this level: effect starts at 1, the others at 0."""
    return level - 1 if path == "effect" else level

@src("Research.cs:Research.AtATime", "Research.cs:Research.ExtraYield", "Research.cs:Research.Yield", "Shop.cs:Shop.ItemsFor")
def extra(level): return whole(steps(level))

@src("Research.cs:Research.Price")
def price(g, level): return round_int(F(g["price"] * (1 + 0.5 * steps(level)) * SET["price"]))

@src("Research.cs:Research.Quotas", "Research.cs:Research.QuotasName", "Research.cs:Research.DurationName", "Research.cs:Research.NewEffect", "Research.cs:Research.FinishQuotaFor", "Research.cs:Research.QuotaReached", "Research.cs:Research.OnShipLeft")
def lasts_for(level):
    q = whole(steps(level))
    return q, "one moon" if q <= 0 else "one quota" if q == 1 else f"{q} quotas" if q < SET["permanent"] else "permanent"

@src("GearUse.cs:GearUse.UsesFor", "Research.cs:Research.UsesName")
def uses(level):
    n = None if steps(level) >= SET["permanent"] else whole(1 + 2 * steps(level))
    return n, "unlimited uses" if n is None else "1 use" if n == 1 else f"{n} uses"

@src("Weapons.cs:Weapons.Cost", "Weapons.cs:Weapons.Shots", "Weapons.cs:Weapons.CanFire", "ExactCharge.cs:ExactCharge.Now", "ExactCharge.cs:ExactCharge.Sent")
def battery(g, level):
    cost = F(max(F(0.0001), F(g["battery"]) * pow_(0.75, steps(level))))
    return cost, floor_int(F(F(1 / cost) + F(0.001)))

@src("VanillaUpgrades.cs:VanillaUpgrades.EffectLevel", "VanillaUpgrades.cs:VanillaUpgrades.Strength")
def strength(l): return F(1 + F(0.25) * (l - 1))
@src("VanillaUpgrades.cs:VanillaUpgrades.Lasts")
def lasts(level): return F(1 + 0.5 * steps(level))
@src("VanillaUpgrades.cs:VanillaUpgrades.TimeShare")
def time_share(level): return pow_(0.8, steps(level))
@src("VanillaUpgrades.cs:VanillaUpgrades.Shells", "VanillaUpgrades.cs:VanillaUpgrades.MaxShells", "VanillaUpgrades.cs:VanillaUpgrades.MoreShells")
def shells(level): return 2 + whole(steps(level))


def show(x):
    """A number for a page: up to 2 decimal places."""
    if isinstance(x, (bool, str)) or x is None: return str(x)
    s = format(decimal.Decimal(repr(round(x, 6))).quantize(decimal.Decimal("0.01"), rounding=decimal.ROUND_HALF_UP), "f")
    return s.rstrip("0").rstrip(".")

def col(key, title, value, unit=""): return dict(key=key, title=title, value=value, text=value if isinstance(value, str) else show(value) + unit)
def less(m): return 100 * (1 - m)
@src("Effects.cs:DamagePatch.Prefix")
def damage(amount, mult): return max(0, round_int(amount * F(mult))) if mult < 1 else amount
def percent_text(m): return str(round(100 * (1 - m)))   # Math.Round(100 * (1 - mult))

# Each function gives the columns at an effect level, and what the bench says. l is the level it works at.
EFFECT = {}
def gear_effect(i, *specs):
    def add(fn):
        EFFECT[i] = fn
        fn.__name__ = "effect of " + i
        return src("gear:" + i, *specs)(fn)
    return add

def hits(mult, what): return [col(f"{what}_{n}_becomes", f"{n} {what} becomes", damage(n, mult)) for n in (100, 20, 5)]

@gear_effect("featherfall", "Effects.cs:Effects.FeatherfallMult")
def _(l):
    m = 0.0 if l >= 5 else pow_(0.6, l)
    return [col("less_fall_damage_percent", "Less fall damage", less(m), "%")] + hits(m, "fall damage"), "no fall damage" if l >= 5 else percent_text(m) + "% less fall damage"
@gear_effect("plating", "Effects.cs:Effects.PlatingMult")
def _(l):
    m = pow_(0.85, l)
    return [col("less_damage_percent", "Less damage", less(m), "%")] + hits(m, "damage"), percent_text(m) + "% less damage"
@gear_effect("hushed", "GearEffects.cs:GearEffects.HushedMult", "StealthPatches.cs:HushedStepsPatch.Prefix")
def _(l):
    m = pow_(0.75, l)
    return [col("less_noise_percent", "Less noise range and loudness", less(m), "%"), col("noise_30_m_reaches_m", "A 30 m noise is cut to", 30 * m, " m")], "heard " + percent_text(m) + "% less far"
@gear_effect("lowprofile", "GearEffects.cs:GearEffects.LowProfileMult", "StealthPatches.cs:LowProfilePatch.Hidden")
def _(l):
    m = pow_(0.8, l)
    return [col("less_sight_percent", "Less sight range", less(m), "%"), col("sight_50_m_reaches_m", "A 50 m sight check is cut to", 50 * m, " m")], "seen " + percent_text(m) + "% less far"
@gear_effect("headlamp", "GearEffects.cs:GearEffects.Headlamps")
def _(l): return [col("range_m", "Light range", 14 + 5 * l, " m"), col("beam_degrees", "Beam angle", min(90, 55 + 8 * l), " degrees")], net(14 + 5 * l, 1) + " m beam"
@gear_effect("wayfinder", "Wayfinder.cs:Wayfinder.Update")
def _(l):
    t = "main entrance" if l < 2 else "main entrance and fire exits" if l < 3 else "all exits, with distances"
    return [col("shows", "What the bar shows", t[0].upper() + t[1:])], t
@gear_effect("fogvision", "GearEffects.cs:GearEffects.FogMult", "GearEffects.cs:GearEffects.FogVision")
def _(l): return [col("fog_times_thinner", "Fog is thinner by", 1 + 1.5 * l, "x")], f"fog {net(1 + 1.5 * l, 1)}x thinner"
@gear_effect("exo", "Exoskeleton.cs:Exoskeleton.Mult", "Exoskeleton.cs:Exoskeleton.Prefix", "Exoskeleton.cs:Exoskeleton.Postfix")
def _(l):
    m = pow_(0.85, l)
    return [col("lighter_percent", "Carried weight feels lighter by", less(m), "%"), col("weight_2_feels_like", "A carry weight of 2 feels like", 1 + m)], f"carried weight feels {round_int(100 * F(1 - m))}% lighter"
@gear_effect("floatvest", "GearEffects.cs:GearEffects.FloatMult", "GearEffects.cs:GearEffects.FloatVest")
def _(l):
    m = pow_(0.6, l)
    return [col("slower_percent", "Sinking and air loss are slower by", less(m), "%"), col("air_lasts_times", "Air lasts", 1 / m, "x as long")], f"sink and lose air {percent_text(m)}% slower"

def keeps(l): return [col("keeps_items", "Your items", "You keep them" if l >= 2 else "You drop them")], "keeps what you carry" if l >= 2 else "you drop what you carry"
@gear_effect("recall", "GearUse.cs:GearUse.Recall")
def _(l): return keeps(l)
@gear_effect("relay", "GearUse.cs:GearUse.Relay")
def _(l): return keeps(l)
@gear_effect("lidar", "Lidar.cs:Lidar.Range", "Lidar.cs:Lidar.Seconds", "Lidar.cs:Lidar.Pulse")
def _(l): return [col("range_m", "Range", 15 + 5 * l, " m"), col("seconds", "Dots last", 4 + 2 * l, " s"), col("directions", "Directions checked", min(10000, 600 + round_int(200 * l)))], f"{net(15 + 5 * l, 0)} m, shows {net(4 + 2 * l, 0)} s"
@gear_effect("jammer", "GearUse.cs:GearUse.JamSeconds", "GearUse.cs:GearUse.OnHost")
def _(l): return [col("range_m", "Range", 12 + 4 * l, " m"), col("seconds", "Traps stay off for", 6 + 3 * l, " s")], f"{net(12 + 4 * l, 1)} m, {net(6 + 3 * l, 1)} s"
@gear_effect("scare", "GearUse.cs:GearUse.OnHost")
def _(l): return [col("range_m", "Range", 10 + 3 * l, " m"), col("stun_seconds", "Stun", 1.5 + 0.75 * l, " s")], f"{net(10 + 3 * l, 1)} m, {net(1.5 + 0.75 * l, 1)} s stun"
@gear_effect("stim", "GearUse.cs:GearUse.Stim")
def _(l): return [col("extra_speed_percent", "Extra speed", 15 * l, "%"), col("seconds", "Lasts", 6 + 2 * l, " s")], f"+{net(15 * l, 1)}% speed for {net(6 + 2 * l, 1)} s"
@gear_effect("flare", "GearUse.cs:GearUse.OnHost", "GearUse.cs:GearUse.Flare")
def _(l): return [col("seconds", "Burns for", 60 + 30 * l, " s")], f"burns {net(60 + 30 * l, 0)} s"

@gear_effect("jar", "Specimens.cs:Specimens.Reach", "Specimens.cs:Specimens.CanJar")
def _(l):
    r = F(F(2.2) + F(0.4) * l)
    return [col("reach_m", "Reach, small creatures", r, " m"), col("reach_big_m", "Reach, big creatures", r + 2, " m"), col("catches_awake", "Catches small ones awake", "Yes" if l >= 3 else "No")], \
        f"reach {net(r, 1)} m" + (", catches small creatures even awake" if l >= 3 else "")
@gear_effect("sporebomb", "Specimens.cs:Specimens.CloudRadius", "Specimens.cs:Specimens.CloudSeconds")
def _(l): return [col("radius_m", "Cloud radius", 4 + l, " m"), col("seconds", "Lasts", 10 + 5 * l, " s")], f"{net(4 + l, 0)} m cloud for {net(10 + 5 * l, 0)} s"
@gear_effect("slimetrap", "Specimens.cs:Specimens.SlimeSeconds")
def _(l): return [col("seconds", "Lasts", 20 + 10 * l, " s")], f"lasts {net(20 + 10 * l, 0)} s"
@gear_effect("hook", "Specimens.cs:Specimens.HookReach")
def _(l): return [col("reach_m", "Hook reach", 10 + 4 * l, " m")], f"reach {net(10 + 4 * l, 0)} m"
@gear_effect("cloak", "Specimens.cs:Specimens.CloakSeconds")
def _(l): return [col("seconds", "Hidden for", 5 + 2.5 * l, " s")], f"unseen for {net(5 + 2.5 * l, 1)} s"
@gear_effect("stasis", "Specimens.cs:Specimens.StasisSeconds")
def _(l): return [col("stun_seconds", "Stun", 8 + 4 * l, " s")], f"frozen for {net(8 + 4 * l, 0)} s"
@gear_effect("decoy", "Specimens.cs:Specimens.DecoySeconds")
def _(l): return [col("seconds", "Plays for", 15 + 5 * l, " s")], f"plays for {net(15 + 5 * l, 0)} s"

@gear_effect("frag", "Weapons.cs:GrenadePatch.Postfix")
def _(l): return [col("kill_radius_m", "Kill radius", 2 + 0.5 * l, " m"), col("damage_radius_m", "Damage radius", 5 + l, " m"), col("nonlethal_damage", "Non-lethal damage setting", whole(40 + 10 * l))], \
    f"kills within {net(2 + 0.5 * l, 1)} m, hurts within {net(5 + l, 1)} m"
@gear_effect("arc", "Weapons.cs:Weapons.Fire", "Weapons.cs:Weapons.OnHostHit")
def _(l): return [col("damage", "Damage", whole(1 + l)), col("stun_seconds", "Stun", 1.5 + 0.5 * l, " s")], f"{whole(1 + l)} damage, stuns {net(1.5 + 0.5 * l, 1)} s"
@gear_effect("shrink", "Weapons.cs:Weapons.OnHostHit", "Weapons.cs:Weapons.Shrink")
def _(l): return [col("seconds", "Shrunk for", round_int(15 + 10 * l), " s")], f"half size for {net(15 + 10 * l, 0)} s"
@gear_effect("freeze", "FreezeRay.cs:FreezeRay.HitsToFreeze", "FreezeRay.cs:FreezeRay.FrozenSeconds", "FreezeRay.cs:FreezeRay.OnHostHit")
def _(l):
    n = max(2, 5 - whole(l))
    return [col("hits_to_freeze", "Hits to freeze", n), col("frozen_seconds", "Frozen for", 2 + l, " s")], f"{n} hits freeze it for {net(2 + l, 0)} s, double damage while frozen"

VU = "VanillaUpgrades.cs:VanillaUpgrades."
@gear_effect("v_shovel", VU + "Refresh")
def _(l): return [col("hit_strength", "Hit strength", whole(l))], f"hits {whole(l)}x as hard"
@gear_effect("v_knife", VU + "Refresh")
def _(l): return [col("extra_damage", "Extra damage per hit", whole(l) - 1)], f"+{whole(l) - 1} damage a hit"
def light(l): return [col("light_percent", "Light range and brightness", 100 * strength(l), "% of vanilla")], f"{net(100 + 25 * (l - 1), 1)}% light"
@gear_effect("v_flashlight", VU + "Refresh")
def _(l): return light(l)
@gear_effect("v_proflashlight", VU + "Refresh")
def _(l): return light(l)
@gear_effect("v_walkie", VU + "Refresh")
def _(l): return [col("pickup_percent", "Pickup range", 100 * strength(l), "% of vanilla")], f"{net(100 + 25 * (l - 1), 1)}% pickup range"
@gear_effect("v_jetpack", VU + "Refresh")
def _(l): return [col("thrust_percent", "Thrust", 100 * strength(l), "% of vanilla")], f"{net(100 + 25 * (l - 1), 1)}% thrust"
@gear_effect("v_stun", VU + "StunRadius", VU + "StunSeconds", VU + "OnStunGrenade")
def _(l):
    if l <= 1: return [col("extra_stun_radius_m", "Extra stun radius", "None (vanilla)"), col("extra_stun_seconds", "Extra stun", "None (vanilla)")], "vanilla stun"
    r, s = 12 + 2 * (l - 1), 5 + 1.5 * (l - 1)
    return [col("extra_stun_radius_m", "Extra stun radius", r, " m"), col("extra_stun_seconds", "Extra stun", s, " s")], f"stuns everything within {net(r, 0)} m for {net(s, 1)} s"
@gear_effect("v_zap", VU + "Wait", VU + "FasterWaits")
def _(l): return [col("speed_percent", "Speed", 100 * strength(l), "% of vanilla"), col("wait_percent", "Scanning and lock-on waits", 100 / strength(l), "% of vanilla")], f"locks on {net(100 + 25 * (l - 1), 1)}% as fast"
@gear_effect("v_shotgun", VU + "HitHarder", VU + "MoreDamage")
def _(l): return [col("extra_damage", "Extra damage per hit", whole(l) - 1)], f"+{whole(l) - 1} damage a shot"
NO_EFFECT = {"v_boombox", "v_ladder", "v_lockpicker", "v_tzp", "v_radar", "v_spray", "v_weed"}   # no effect path: the description is just text

VDURATION = {"v_flashlight": "Battery lasts", "v_proflashlight": "Battery lasts", "v_walkie": "Battery lasts", "v_boombox": "Battery lasts", "v_jetpack": "Battery (fuel) lasts", "v_ladder": "Stays up for",
             "v_tzp": "Each can lasts", "v_spray": "Each can lasts", "v_weed": "Each bottle lasts", "v_zap": "Battery lasts"}
VCOOLDOWN = {"v_shovel": "Waits while raising it", "v_knife": "Wait before it can deal damage again", "v_lockpicker": "Time to pick a lock", "v_radar": "Flash recharge time", "v_shotgun": "Waits while reloading"}


@src("Research.cs:Research.Explain", VU + "Refresh", VU + "Tick", VU + "SlowDrain", "VanillaUpgrades.cs:LockPickPatch.Postfix", "VanillaUpgrades.cs:RadarFlashPatch.Postfix", "VanillaUpgrades.cs:KnifePatch.Postfix", VU + "Wait", VU + "FasterWaits")
def results(g, path, level):
    """The result columns for one level of one path, and what the bench says."""
    if path == "effect":
        if g["id"] not in EFFECT: raise Stop(f"{g['name']} has an effect path, but there's no formula for it in tools/wiki_items.py")
        return EFFECT[g["id"]](effect(g, level))
    if path == "yield":
        n, e = 1 + extra(level), extra(level)
        each = [col("per_purchase", "Items from each purchase", n)] if not g["extra"] else [col("shotguns_per_purchase", "Shotguns from each purchase", n), col("ammo_per_purchase", "Ammo from each purchase", n * g["extra"])]
        return each + [dict(key="per_robot_batch_extra", title="Made in each robot batch", value=e, text="1 per player" + (f" + {e}" if e else ""))], str(n)
    if path == "duration":
        if g["id"] == "v_shotgun": return [col("shells", "Shells it holds", shells(level))], str(shells(level))
        if g["vanilla"]: return [col("lasts_times", VDURATION[g["id"]], lasts(level), "x as long")], net(lasts(level), 2) + "x"
        cost = col("price_credits", "Price", price(g, level))
        if g["look"]:
            n, t = uses(level)
            return [col("uses", "Uses per item", "Unlimited" if n is None else n), cost], t
        return [col("duration", "How long it lasts", (t := lasts_for(level)[1])[0].upper() + t[1:]), cost], t
    if g["battery"] > 0:
        c, n = battery(g, level)
        return [col("battery_percent_per_shot", "Battery per shot", 100 * c, "%"), col("shots_per_charge", "Shots per full charge", n)], str(n)
    if g["vanilla"]:
        share = time_share(level)
        out = [col("time_percent", VCOOLDOWN[g["id"]], 100 * share, "% of vanilla")]
        if g["id"] == "v_knife":
            gap = number("VanillaUpgrades.cs:KnifePatch.Postfix", r"-= ([\d.]+)f \* \(1f - TimeShare")
            out.append(col("seconds", f"The same wait, from {show(gap)} s", gap * share, " s"))
        return out, net(F(100 * F(1 - share)), 1) + "%"
    return [col("wait_seconds", "Wait between uses", wait(g, level), " s")], net(wait(g, level), 2) + " s"


# ---------------- what can be researched into what (Catalog.cs and ScrapMatch.cs) ----------------
def dictionary(file, name):
    text = cs(file)
    m = re.search(rf"\b{name} = new Dictionary<string, string\[\]>\s*\{{", text)
    if not m: raise Stop(f"{file}: the word list {name} has moved")
    return {k: quoted(v) for k, v in re.findall(r'\["(\w+)"\] = new\[\] \{([^}]*)\}', text[m.end():closing(text, m.end() - 1)])}

@src("Catalog.cs:Catalog.Norm")
def norm(s): return "".join(c for c in (s or "").lower() if c.isalnum())

@src("ScrapMatch.cs:ScrapMatch.Words")
def words(name):
    spaced, last = "", " "
    for c in name:
        if c.isupper() and last.islower(): spaced += " "
        spaced += c.lower() if c.isalnum() else " "
        last = c
    cut = (w[:-1] if len(w) > 3 and w.endswith("s") and not w.endswith("ss") else w for w in spaced.split())
    return {w for w in cut if w not in FILLER}

@src("Catalog.cs:Catalog.TagsFor", "Catalog.cs:Catalog.LoadPatches", "Catalog.cs:Catalog.ParseConfigTags", "ScrapMatch.cs:ScrapMatch.WordTags", "ScrapMatch.cs:ScrapMatch.IsScrap")
def tags_why(name, is_scrap):
    """{tag: why the item has it}, with default settings and no other mods."""
    n = norm(name)
    if n in PATCHES: return {t: "hand-picked" for t in PATCHES[n]}
    out = {}
    for t, ws in GUESS.items():
        for w in ws:
            if w in n: out.setdefault(t, []).append(f'"{w}" is in its name')
    if is_scrap:
        mine = words(name)
        for t, ws in WORDS.items():
            for w in ws:
                if w in mine: out.setdefault(t, []).append(f'it has the word "{w}"')
    return {t: " and ".join(dict.fromkeys(w)) for t, w in out.items()}

@src("Catalog.cs:Catalog.Lists")
def lists(g, name): return norm(name) in {norm(i) for i in g["items"]}

@src("Catalog.cs:Catalog.DirectlyFedBy")
def raw_direct(name, is_scrap):
    t = tags_why(name, is_scrap)
    return [g for g in GEAR if lists(g, name) or set(t) & set(g["tags"])]

@src("Catalog.cs:Catalog.Feeds", "Catalog.cs:Catalog.GearFedBy")
def direct(name, is_scrap):
    """What this item feeds, after the even spread."""
    out = [g for g in raw_direct(name, is_scrap) if g["id"] not in SPREAD_OFF.get(norm(name), ())]
    return out + [g for g in GEAR if g["id"] in SPREAD_ON.get(norm(name), ()) and g not in out]

def fnv(text):
    h = 2166136261
    for c in text.encode("utf-16-le").decode("utf-16-le"): h = ((h ^ ord(c)) * 16777619) & 0xFFFFFFFF
    return h

@src("Spread.cs:Spread.Build", "Spread.cs:Spread.Mix", "Spread.cs:Spread.Raw", "Spread.cs:Spread.Projects", "Spread.cs:Spread.Removed", "Spread.cs:Spread.Added", "Spread.cs:Spread.Mark")
def spread(items):
    """The even spread (queue 5hh) on a new save (nothing locked yet): {item: gear ids it lets go of}, {item: gear ids it gets}."""
    off, on = {}, {}
    projects = [g for g in GEAR if g["id"] != "robot"]
    if not projects: return off, on
    endless = {g["id"] for g in projects if open_ended(g)}
    feeds = {n: {g["id"] for g in raw_direct(n, True) if g["id"] != "robot"} for n in items}
    load = {g["id"]: sum(1 for f in feeds.values() if g["id"] in f) for g in projects}
    cap = 2.0 * sum(load.values()) / len(projects)
    mix = lambda a, b: fnv(norm(a) + "|" + b)
    for g in sorted(projects, key=lambda p: (-load[p["id"]], p["id"].encode("utf-16-be"))):
        gid = g["id"]
        while load[gid] > cap:
            can = [n for n in items if gid in feeds[n] and not lists(g, n)]
            if not can: break
            pick = min(can, key=lambda n: (-len(feeds[n]), mix(n, gid), n.encode("utf-16-be")))
            feeds[pick].discard(gid); load[gid] -= 1
            off.setdefault(norm(pick), set()).add(gid)
            if feeds[pick] & endless: continue
            to = [x for x in projects if x["id"] != gid and x["id"] in endless and x["id"] not in feeds[pick] and load[x["id"]] + 1 <= cap]
            if not to:
                feeds[pick].add(gid); load[gid] += 1; off[norm(pick)].discard(gid); break
            t = min(to, key=lambda x: (load[x["id"]], mix(pick, x["id"]), x["id"].encode("utf-16-be")))
            feeds[pick].add(t["id"]); load[t["id"]] += 1
            on.setdefault(norm(pick), set()).add(t["id"])
    return off, on

@src("ScrapMatch.cs:ScrapMatch.OpenEnded")
def open_ended(g):
    if g["id"] == "robot": return True
    if g["requires"]: return False
    if g["vanilla"]: return bool(g["tracks"])
    return (g["max"] == 0 and "effect" in g["tracks"]) or "yield" in g["tracks"] or (g["battery"] > 0 and "cooldown" in g["tracks"])

@src("ScrapMatch.cs:ScrapMatch.Extra", "ScrapMatch.cs:ScrapMatch.Closest", "ScrapMatch.cs:ScrapMatch.Overlap", "ScrapMatch.cs:ScrapMatch.Trigrams", "ScrapMatch.cs:ScrapMatch.Mix", "ScrapMatch.cs:ScrapMatch.special")
def check_no_closest_match(name):
    """Scrap that only feeds projects that run out also counts as its closest vanilla scrap. Nothing the game or this mod
    adds needs that now, so it isn't worked out here. If something ever does, this stops instead of leaving it out."""
    if not any(open_ended(g) for g in raw_direct(name, True)):
        raise Stop(f"{name} needs a closest match (ScrapMatch.Closest), which tools/wiki_items.py doesn't work out. It has to be added before the pages can be right.")


# In the game's own item list (v81, found by the wiki test), but not scrap, free, and not on any moon. The mod accepts them.
HIDDEN = ["Binoculars", "Mapper"]
HIDDEN_NOTE = "It's in the game's item list, but we don't know a normal way to get one"


@src("Runner.cs:Runner.Researchable", "Runner.cs:Runner.Options", "Weapons.cs:Weapons.IsCopy")
def accepts(g, scrap, others):
    """Everything that works for this gear: the bench takes scrap, and anything else that a recipe or tag covers. Which
    item it is makes no difference to the project, so it works for the unlock and for every path."""
    ways = ["repair"] if g["id"] == "robot" else (["unlock"] if not g["vanilla"] else []) + paths(g)
    out = []
    for name, kind, is_scrap in scrap + others:
        why, t = [], tags_why(name, is_scrap)
        if lists(g, name): why.append("the item itself" if g["vanilla"] == name else "named in the recipe")
        hit = {k: t[k] for k in g["tags"] if k in t}
        why += [f"tag `{k}`: {v}" for k, v in hit.items()]
        if is_scrap and g["id"] in SPREAD_OFF.get(norm(name), ()): why = []
        if is_scrap and g["id"] in SPREAD_ON.get(norm(name), ()): why = ["the even spread: it had no other project that never runs out"]
        if why: out.append(dict(item=name, kind=kind, scrap=is_scrap, named=lists(g, name), tags=sorted(hit), why=why, works_for=ways))
    return out


def load_vanilla():
    text = cs("ScrapMatch.cs")
    m = re.search(r"static readonly Known\[\] vanilla =\s*\{", text)
    if not m: raise Stop("ScrapMatch.cs: the list of the game's scrap has moved")
    body = text[m.end():closing(text, m.end() - 1)]
    out = [(x[1], x[2] == "true", x[3] == "true") for x in re.finditer(r'K\("([^"]+)"(?:, (true|false))?(?:, (true|false))?\)', body)]
    if len(out) != body.count("K("): raise Stop("ScrapMatch.cs: some of the game's scrap couldn't be read")
    return out


# ---------------- items you find or collect ----------------
def make_call(spec, item):
    """The numbers in a UsableItems.Make(...) call."""
    m = re.search(rf"Make\(null, {item},.*?rarity: (\d+), min: (\d+), max: (\d+), weight: ([\d.]+)f", source(spec), re.S)
    if not m: raise Stop(f"{spec}: can't read the item {item}")
    return dict(spawn_weight=int(m[1]), min_value=int(m[2]), max_value=int(m[3]), weight=float(m[4]))


def load_found():
    """Scrap and other things you find, with their numbers."""
    reg, br = "UsableItems.cs:UsableItems.Register", "BrokenRobotItem.cs:BrokenRobotItem."
    out = [dict(name=const("UsableItems.cs", "CoreName"), type="scrap", two_handed=False, metal=False, **make_call(reg, "CoreName")),
           dict(name=const("UsableItems.cs", "ThrusterName"), type="scrap", two_handed=False, metal=False, **make_call(reg, "ThrusterName")),
           dict(name=const("BrokenRobotItem.cs", "ItemName"), type="scrap", two_handed="twoHanded = true" in source(br + "Register"), metal="isConductiveMetal = true" in source(br + "Register"), spawn_weight=int(number(br + "Rarity", r"= (\d+)")),
                min_value=int(number(br + "Register", r"minValue = (\d+)")), max_value=int(number(br + "Register", r"maxValue = (\d+)")), weight=number(br + "Register", r"weight = ([\d.]+)f"))]
    if len(re.findall(r"\bMake\(null,", cs("UsableItems.cs"))) != 2: raise Stop("UsableItems.cs: the scrap this mod adds has changed")
    s = re.search(r"rarity: (\d+), min: k\.Big \? (\d+) : (\d+), max: k\.Big \? (\d+) : (\d+), weight: k\.Big \? ([\d.]+)f : ([\d.]+)f", source("Specimens.cs:Specimens.Register"))
    t = re.search(r"rarity: (\d+),\s*min: turret \? (\d+) : (\d+), max: turret \? (\d+) : (\d+), weight: turret \? ([\d.]+)f : ([\d.]+)f", source("TrapItems.cs:TrapItems.Register"))
    if not s or not t or int(s[1]) or int(t[1]): raise Stop("specimens or packed-up traps are registered differently now")
    pick = lambda m, first: dict(spawn_weight=0, min_value=int(m[2 if first else 3]), max_value=int(m[4 if first else 5]), weight=float(m[6 if first else 7]))
    for k in KINDS: out.append(dict(name=k["item"], type="sample" if k["big"] else "specimen", kind=k, two_handed=False, metal=False, **pick(s, k["big"])))
    for const_name, first in (("TurretName", True), ("MineName", False)): out.append(dict(name=const("TrapItems.cs", const_name), type="trap", two_handed=True, metal=True, **pick(t, first)))
    return out


# ---------------- moons ----------------
def load_moons():
    """The moons' data, or None if it isn't there yet."""
    if not os.path.isfile(MOONS): return None
    try: data = json.load(open(MOONS, encoding="utf-8"))
    except (ValueError, OSError) as e: raise Stop(f"tools/wiki_moons.json can't be read: {e}")
    def need(ok, what):
        if not ok: raise Stop("tools/wiki_moons.json: " + what)
    def num(x, low=0): return isinstance(x, (int, float)) and not isinstance(x, bool) and math.isfinite(x) and x >= low
    need(isinstance(data, dict) and isinstance(data.get("moons"), list) and data["moons"], "it needs a list of moons")
    need(num(data.get("amount_multiplier")) and data["amount_multiplier"] > 0, 'it needs "amount_multiplier" at the top (the game\'s scrap amount multiplier)')
    need(isinstance(data.get("game"), str), 'it needs "game", such as "v81"')
    own = {norm(f["name"]) for f in FOUND}
    for m in data["moons"]:
        who = m.get("name") if isinstance(m, dict) else None
        need(isinstance(who, str) and who, "a moon has no name")
        need("cost" in m and (m["cost"] is None or num(m["cost"])), f"{who}: cost is missing or wrong (use null if it isn't known)")
        need(all(type(m.get(k)) is int and m[k] >= 0 for k in ("min_scrap", "max_scrap")) and m["min_scrap"] <= m["max_scrap"], f"{who}: min_scrap or max_scrap is missing or wrong (they're whole numbers)")
        need(isinstance(m.get("buildings"), list) and all(isinstance(b, dict) and type(b.get("type")) is int and num(b.get("rarity")) for b in m["buildings"]), f"{who}: buildings is missing or wrong. It's a list of types and rarities, and can be empty.")
        need(m.get("spawns_scrap", True) is True, f"{who}: scrap doesn't spawn there, so it shouldn't be in this file")
        need(isinstance(m.get("scrap"), list), f"{who}: it needs a scrap list")
        for s in m["scrap"]:
            need(isinstance(s, dict) and isinstance(s.get("item"), str) and s["item"] and num(s.get("rarity")), f"{who}: a scrap entry needs an item and a rarity of 0 or more")
            need(norm(s["item"]) not in own, f"{who}: {s['item']} is this mod's own scrap. It should only have the game's own data, because this mod's scrap is added here.")
    need(len({m["name"] for m in data["moons"]}) == len(data["moons"]), "a moon is listed twice")
    return data


UNCOUNTED = {"7 Dine": "an average that includes hard-to-reach scrap"}   # 236 and 219 pieces on two test landings, 2026-11-29; we don't know how many can be reached
MINESHAFT, MINESHAFT_EXTRA = 4, 6   # the game's v81 code, RoundManager.SpawnScrapInLevel, as read by the main session on 2026-11-29

def amounts(m):
    """[(chance, pieces)] for one visit, and whether the buildings are known. This is how the game's v81 code does it:
    (int)(random.Next(min_scrap, max_scrap) * amount_multiplier). The random number is never max_scrap, unless that's the
    same as min_scrap. Each result is cut to a whole number, then mineshafts add 6. Days with mostly one item and challenge
    moons are left out."""
    rolls = list(range(m["min_scrap"], m["max_scrap"])) or [m["min_scrap"]]
    total = sum(b["rarity"] for b in m["buildings"])
    mine = sum(b["rarity"] for b in m["buildings"] if b["type"] == MINESHAFT) / total if total else 0.0
    out = []
    for r in rolls:
        n = int(F(r * F(MOON["amount_multiplier"])))
        out += [(chance / len(rolls), n + more) for chance, more in ((1 - mine, 0), (mine, MINESHAFT_EXTRA)) if chance > 0]
    return out, total > 0


@src("BrokenRobotItem.cs:BrokenRobotOnEveryMoon.Prefix", "BrokenRobotItem.cs:BrokenRobotItem.Register", "UsableItems.cs:UsableItems.Make", "UsableItems.cs:UsableItems.Register", "Rules.cs:Rules.ApplyScrap")
def best_moons(wanted):
    """Expected pieces on one visit, best moon first. This mod adds its scrap to every moon's list, which also makes the
    totals bigger. It then adds one Broken robot if the normal scrap doesn't have one, on top of the normal number."""
    robot = norm(const("BrokenRobotItem.cs", "ItemName"))
    wanted, rows = {norm(w) for w in wanted}, []
    for m in MOON["moons"]:
        weight, label = {}, {}
        for s in m["scrap"] + [dict(item=f["name"], rarity=f["spawn_weight"]) for f in FOUND if f["spawn_weight"]]:
            weight[norm(s["item"])] = weight.get(norm(s["item"]), 0) + s["rarity"]; label.setdefault(norm(s["item"]), s["item"])
        total = sum(weight.values())
        useful = {k: v for k, v in weight.items() if k in wanted and v > 0}
        chances, sure = amounts(m)
        amount = sum(c * n for c, n in chances)
        expected = amount * sum(useful.values()) / total if total else 0.0
        added = 0.0
        if robot in wanted and total:
            # the chance that no Broken robot spawned, averaged over the possible numbers of pieces
            p = weight[robot] / total
            added = sum(c * (1 - p) ** n for c, n in chances)
            expected += added
        if expected <= 0: continue
        common = min(useful, key=lambda k: (-useful[k], label[k])) if useful else robot
        rows.append(dict(moon=m["name"], uncounted=m["name"] in UNCOUNTED, cost=m["cost"], expected=expected, buildings_known=sure, guaranteed_part=added, average_pieces=amount, accepted_weight=sum(useful.values()), total_weight=total,
                         most_common=label[common], most_common_weight=weight[common]))
    rows.sort(key=lambda r: (-round(r["expected"], 9), r["cost"] is None, r["cost"] or 0, r["moon"]))
    top = rows[:5]
    free = next((r for r in rows if r["cost"] == 0), None)
    return top, free if free and not any(r["cost"] == 0 for r in top) else None


def on_moons():
    """Every item on at least one moon's list with a weight above 0, with this mod's scrap added."""
    return {norm(s["item"]) for m in MOON["moons"] for s in m["scrap"] if s["rarity"] > 0} | {norm(f["name"]) for f in FOUND if f["spawn_weight"]}


# ---------------- writing the pages ----------------
def table(head, rows):
    esc = lambda x: str(x).replace("|", "\\|")
    return "\n".join(["| " + " | ".join(head) + " |", "|" + "---|" * len(head)] + ["| " + " | ".join(map(esc, r)) + " |" for r in rows])

def file_for(name): return "Item-" + re.sub(r"[^A-Za-z0-9-]+", "-", name).strip("-") + ".md"
def link(name): return f"[{name}]({file_for(name)})" if name in PAGES else name
def cap(t): return t[0].upper() + t[1:]
def credits(n): return f"{show(n)} credits"
def either(xs): return xs[0] if len(xs) == 1 else ", ".join(xs[:-1]) + " or " + xs[-1]
def listed(xs): xs = list(xs); return xs[0] if len(xs) == 1 else ", ".join(xs[:-1]) + " and " + xs[-1]

TYPES = [   # the order on All-Items, each type's overview page, and what it's called
    ("wearable", "Wearable-Gear.md", "Passive upgrades"), ("usable", "Usable-Gear.md", "Usable gear"), ("specimen gear", "Specimens.md", "Specimen Jar and specimen gear"), ("weapon", "Weapons.md", "Weapons"),
    ("vanilla", "Upgrading-Vanilla-Items.md", "Vanilla items with upgrades"), ("specimen", "Specimens.md", "Specimens"), ("sample", "Specimens.md", "Tissue samples"),
    ("scrap", "Research.md", "Scrap added to moons"), ("trap", "The-Company-Base.md", "Packed-up traps")]
EXTRA_OVERVIEW = {"Broken robot": "Robots.md"}


@src("Kits.cs:Kits.Passive", "Kits.cs:Kits.NameFor", "Kits.cs:Kits.Register", "Weapons.cs:Weapons.MakeCopies")
def type_of(g):
    if g["vanilla"]: return "vanilla"
    if g["battery"] or g["spawn"]: return "weapon"
    if not g["look"]: return "wearable"
    return "specimen gear" if g["id"] == "jar" or set(g["items"]) & {k["item"] for k in KINDS} else "usable"


def page_list():
    """Every page: {name: (type, gear or None, found item or None)}."""
    out = {}
    for g in GEAR:
        if g["id"] != "robot": out[g["vanilla"] or g["name"]] = (type_of(g), g, None)
    for f in FOUND: out[f["name"]] = (f["type"], None, f)
    if len({file_for(n).lower() for n in out}) != len(out) or len(out) != len(GEAR) - 1 + len(FOUND): raise Stop("two items would have the same page")
    return out


def load_text():
    """{page: {"code": [...], "parts": {heading: text}}} from the text file."""
    if not os.path.isfile(TEXT): raise Stop("tools/wiki_items_text.md is missing")
    out, page, head = {}, None, None
    for line in open(TEXT, encoding="utf-8").read().splitlines():
        if line.startswith("# "):
            page, head = line[2:].strip(), None
            if page in out: raise Stop(f"wiki_items_text.md: {page} is there twice")
            out[page] = dict(code=[], parts={})
        elif page is None: continue
        elif line.startswith("@code "): out[page]["code"] += line[6:].split()
        elif line.startswith("## "): head = line[3:].strip(); out[page]["parts"][head] = []
        elif head: out[page]["parts"][head].append(line)
        elif line.strip(): raise Stop(f"wiki_items_text.md: this line in {page} needs a ## heading above it: {line[:50]}")
    for p in out.values(): p["parts"] = {h: "\n".join(t).strip() for h, t in p["parts"].items()}
    return out

HEADINGS = ["What it does", "How to get it", "How to use it", "How it works with other things", "Good to know", "Related pages"]
PATH_NAME = {"effect": "Effect", "duration": "Duration", "yield": "Yield", "cooldown": "Cooldown"}


def path_note(g, path):
    """What a path changes, in one sentence."""
    if path == "yield": return "You get more from each purchase, for the same price. Each robot batch makes more too."
    if path == "duration":
        if g["id"] == "v_shotgun": return "The Shotgun holds more shells."
        if g["vanilla"]: return "It lasts longer. The vanilla time comes from the game, so the table shows how many times longer it is."
        if g["look"]: return "Each item has more uses, and costs more. The number of uses is set when an item is first used."
        raise Stop(f"{g['name']}: passive upgrades have no duration path any more")
    if path == "cooldown":
        if g["battery"] > 0: return "Each shot uses less battery. It doesn't make the gun fire faster. **In 0.5.3 and later,** you get the number of shots in this table. We fired each gun until it was empty at levels 0 to 10, with one player, and they all matched. **In 0.5.2,** the game rounds the charge to a whole percentage after each shot, so you can get more or fewer shots than the table says. At levels 8 to 10, our test stopped the Turret SMG after it had fired more than twice as many, and from the code, those shots were free."
        if g["vanilla"]: return "It works faster. The vanilla time comes from the game, so the table shows the share of that time it takes." + (" The seconds use the 0.43 s wait in the mod's code." if g["id"] == "v_knife" else "")
        return "You don't wait as long between uses. The wait is never less than 1 second."
    return TEXTS[name_of(g)]["parts"].get("Effect path", "It gets stronger.")


def name_of(g): return g["vanilla"] or g["name"]


def path_table(g, path):
    """(Markdown, data for the JSON)."""
    start, rows, data, total, level = SET["start_effect"] if path == "effect" else SET["start_duration"], [], {}, 0, 0
    level, before, before_bench = start, None, None
    bench_col = path == "effect" and any(abs(c["value"] - round(c["value"], 1)) > 1e-4 or "percent" in c["key"] and c["value"] % 1 > 1e-4
                                         for l in range(start, TOP + 1) for c in results(g, path, l)[0][:2] if isinstance(c["value"], (int, float)) and not g["vanilla"])
    heads = None
    while True:
        cells, bench = results(g, path, level)
        heads = [c["title"] for c in cells]
        step = step_for(path, level)
        need = pieces(step) if step >= 1 else 0
        total += need
        shown = []
        same = before is not None and [c["value"] for c in cells] == [c["value"] for c in before]
        for i, c in enumerate(cells): shown.append(c["text"] + (" (no change)" if before is not None and not isinstance(c["value"], str) and c["text"] == before[i]["text"] else ""))
        if bench_col: shown.append(bench + (" (same text)" if bench == before_bench else ""))
        first = "Start" if level == start else f"{need:,}"
        rows.append([str(level) + (" (nothing changes)" if same else ""), first, f"{total:,}"] + shown)
        data[str(level)] = dict(step=step, pieces=need, total=total, results={c["key"]: round(c["value"], 6) if isinstance(c["value"], float) else c["value"] for c in cells}, bench=bench,
                                no_change=same, unchanged=[c["key"] for i, c in enumerate(cells) if before is not None and not isinstance(c["value"], str) and c["text"] == before[i]["text"]])
        before, before_bench = cells, bench
        last = not can_go_past(g, path, level)
        if last or (level >= TOP and (can_go_past(g, path, level + 1))): break
        level += 1
    if last: after = f"**Level {level} is the last one.** You can't research this path any further."
    else:
        nxt = step_for(path, level + 1)
        after = f"**It goes on after level {level}, with no limit.** The step to level {level + 1} takes {pieces(nxt):,} pieces. Each later step takes {show(SET['curve'])} times as many, up to 1,000,000 pieces for one step." if SET["path_curve"] == 0 else f"**It goes on after level {level}, with no limit.**"
    if path == "effect":
        after += " Level 1 is what you get when you unlock it, so it doesn't need any more pieces. The unlock's one piece isn't in the total." if not g["vanilla"] else " Level 1 is the same as vanilla."
    text = f"### {PATH_NAME[path]}\n{path_note(g, path)}\n\n" + table(["Level", "Pieces for this step", "Total pieces"] + heads + (["What the bench says"] if bench_col else []), rows) + "\n\n" + after
    return text, dict(start=start, cap=level if last else None, next_step_pieces=None if last else pieces(step_for(path, level + 1)), levels=data)


def facts_for(name, kind, g, f):
    """Rows for "At a glance", and the same numbers for the JSON."""
    rows, data = [], {}
    def add(key, title, value, text=None): rows.append([title, text if text is not None else show(value)]); data[key] = value
    over = EXTRA_OVERVIEW.get(name) or next(p for t, p, _ in TYPES if t == kind)
    title = next(n for t, _, n in TYPES if t == kind)
    add("type", "Type", kind, f"[{title}]({over})")
    if f:
        if f["spawn_weight"]: add("spawn_weight", "Spawn weight on every moon's scrap list", f["spawn_weight"])
        scaled = bool(f["spawn_weight"])
        add("value", "Value", [f["min_value"], f["max_value"]], f"{f['min_value']} to {f['max_value']}" + (", before the game's scrap value multiplier" if scaled else " (random, and not changed by the game's multiplier)"))
        add("item_weight", "Item weight (1 is weightless)", f["weight"])
        add("two_handed", "Needs both hands", f["two_handed"], "Yes" if f["two_handed"] else "No")
        add("conductive", "Conductive metal", f["metal"], "Yes" if f["metal"] else "No")
        if "kind" in f: add("creature", "Comes from", f["kind"]["name"])
        add("upgrade_paths", "Upgrade paths", [], "None")
        return rows, data
    if not g["vanilla"] and kind != "wearable":
        add("base_price", "Price at duration level 0" if "duration" in g["tracks"] else "Price", g["price"], credits(price(g, 0)))
    if not g["vanilla"]:
        add("requires", "Unlock first", g["requires"] and name_of(gear_by_id(g["requires"])), link(name_of(gear_by_id(g["requires"]))) if g["requires"] else "Nothing")
        add("unlock_pieces", "To unlock it", 1, "1 accepted piece (below)")
    if kind == "wearable":
        add("works_for", "Once researched", "whole crew, permanent", "Works for the whole crew, for the rest of the game")
        add("sold", "Sold or made by robots", False, "No: researching it is enough")
    elif g["vanilla"]:
        add("unlock_pieces", "To unlock upgrades", 0, "Nothing, so you can upgrade it straight away")
        add("applies_to", "Upgrades apply to", "every normal copy", "Every normal copy the crew has or finds")
    elif g["battery"]:
        add("shot_wait_seconds", "Wait between shots", g["cooldown"], show(g["cooldown"]) + " s")
        add("battery_percent_per_shot", "Battery per shot at level 0", g["battery"] * 100, show(g["battery"] * 100) + "%")
        r = re.search(r'float range = it\.GearId == "smg" \? ([\d.]+)f : ([\d.]+)f', source("Weapons.cs:Weapons.Fire"))
        if not r: raise Stop("Weapons.cs:Weapons.Fire: the guns' range is worked out differently now")
        add("range_m", "Range", float(r[1 if g["id"] == "smg" else 2]), show(float(r[1 if g["id"] == "smg" else 2])) + " m")
    elif g["spawn"]:
        add("comes_with", "What you get", [g["spawn"], g["extra"]], f"{g['spawn']}" + (f" and {g['extra']} Ammo" if g["extra"] else ""))
    else:
        add("uses", "Uses at duration level 0", uses(0)[0])
        add("wait_seconds", "Wait between uses at cooldown level 0", wait(g, 0), show(wait(g, 0)) + " s")
    if g["look"]: add("item_weight", "Item weight (1 is weightless)", number("UsableItems.cs:UsableItems.Register", r"x\.Look != null\)\)\s*Make\(.*?weight: ([\d.]+)f"))
    ps = paths(g)
    add("upgrade_paths", "Upgrade paths", ps, ", ".join(PATH_NAME[p] for p in ps))
    return rows, data


def how_to_get(name, kind, g, f):
    if f: return ""
    if g["vanilla"]:
        t = "Get it in the usual way for the game. `CRD STORE` doesn't sell the normal version. You don't unlock its upgrades: put one of the items below on a bench at the Company."
        return t
    need = f" You need to unlock {link(name_of(gear_by_id(g['requires'])))} first." if g["requires"] else ""
    if kind == "wearable":
        return (f"Research one piece of anything listed under *What you can research it with*, at a robot's bench at the Company.{need} When the research is finished, "
                "walk up to the robot and confirm it. From then on it works for everyone in the crew, for the rest of the game. There's nothing to buy, carry or turn on, "
                "and each effect level you research applies to everyone straight away. It isn't sold, and robots don't make it. See [Passive upgrades](Wearable-Gear.md).")
    t = f"1. **Unlock it.** Research one piece of anything listed under *What you can research it with*, at a bench at the Company.{need}\n2. **Get one.** Buy it with `CRD STORE` on the ship's terminal, or have a robot make it for free. "
    t += "Bought items come by dropship. Robot-made ones appear at your feet when you take them from the bench."
    if "duration" in g["tracks"]:
        t += f"\n\n**Price:** {g['price']} x (1 + 0.5 x duration level) x `PriceMultiplier` (default {show(SET['price'])}), rounded to a whole number. An exact half rounds to the nearest even number."
    else: t += f"\n\n**Price:** {g['price']} x `PriceMultiplier` (default {show(SET['price'])}). Upgrades don't change it."
    return t + " See [Buying and making gear](Buying-and-Making-Gear.md)."


def ways_text(g, ways):
    if ways == ["repair"]: return "Repair"
    ups = [w for w in ways if w != "unlock"]
    every = "all its paths" if len(ups) > 1 else f"{PATH_NAME[ups[0]].lower()}"
    return f"Unlock and {every}" if "unlock" in ways else cap(every)


def accepts_text(g, found):
    scrap, other = [a for a in found if a["kind"] == "scrap"], [a for a in found if a["kind"] != "scrap"]
    ps = paths(g)
    t = "These are all the vanilla and Company R&D items in the mod's lists that work, with default settings and no other mods. **Any of them can be mixed.**"
    t += f" They all work for {'the unlock and for ' if not g['vanilla'] else ''}{'every upgrade path' if len(ps) > 1 else 'its upgrade path'}."
    row = lambda a: [link(a["item"]), cap("; ".join(a["why"])) + (f". {HIDDEN_NOTE}" if a["kind"] == "hidden" else ""), ways_text(g, a["works_for"])]
    t += "\n\n### Scrap\n" + (table(["Scrap", "Why it works", "Works for"], map(row, scrap)) if scrap else "No scrap works, except anything listed below.")
    if other: t += "\n\n### Other items\n" + table(["Item", "Why it works", "Works for"], map(row, other))
    if g["tags"]: t += f"\n\nOther items, such as modded scrap, can also work if they have the tag {' or '.join(f'`{x}`' for x in g['tags'])}. "
    else: t += "\n\nThere's no tag for this, but a modded item works if it has a name that's in the recipe. "
    close = [n for n, _, _ in VANILLA if lists(g, n) and n not in SPECIAL and any(open_ended(x) and lists(x, n) for x in GEAR)]
    if close: t += f"Some modded scrap also works because its closest vanilla match is {either(close)}. "
    return t + "See [Modded scrap list](Modded-Scrap-List.md) and [Other mods](Other-Mods.md)."


SEPARATE = {"Apparatus", "Hive"}   # the game places these by themselves, not from the normal scrap list
MOON_NOTE = "These are averages with default settings and no other mods. What you find each visit is random. [Scrap list](Scrap-List.md) explains the sums and what they leave out."


def moons_text(name, g, f, found):
    """(Markdown, data). Only used when there's moon data."""
    if f:
        if not f["spawn_weight"]:
            return (f"This isn't normal moon scrap, so there's no table for it. {TEXTS_FOR(name)['parts'].get('Finding it', '')}\n\n{MOON_NOTE}".replace("  ", " "), dict(wanted=[], top=[], best_free=None))
        wanted, intro = [name], "The best moons for finding this item. The table only counts this item."
    else:
        wanted = [a["item"] for a in found if a["kind"] == "scrap"]
        intro = "The best moons for finding any of the scrap listed above, all counted together."
    listed_items = on_moons()
    off = [w for w in wanted if norm(w) not in listed_items]
    top, free = best_moons([w for w in wanted if norm(w) in listed_items])
    out = []
    if top:
        row = lambda r, label="": [label + r["moon"] + (f" ({UNCOUNTED[r['moon']]})" if r["moon"] in UNCOUNTED else "") + ("" if r["buildings_known"] else " (less certain)"), "Less than 0.01" if r["expected"] < 0.005 else show(r["expected"]),
                                   "Not known" if r["cost"] is None else "Free" if r["cost"] == 0 else credits(r["cost"]), link(r["most_common"])]
        out.append(intro + " They're ranked by how many useful pieces you can expect on one visit. The route cost doesn't change the order.")
        out.append(table(["Moon", "Useful pieces you can expect", "Route cost", "Most common useful scrap"], [row(r) for r in top] + ([row(free, "**Best free moon:** ")] if free else [])))
        if not all(r["buildings_known"] for r in top + ([free] if free else [])): out.append("*Less certain* means there's no building data for that moon, so its numbers don't include any extra scrap from mineshafts.")
        if name == const("BrokenRobotItem.cs", "ItemName"): out.append("These numbers include the extra Broken robot that the mod adds if a moon would have none. That's why they're always 1 or more.")
    else:
        others = [a["item"] for a in found if a["kind"] not in ("scrap", "hidden")]
        out.append("**None of the scrap on the moons' normal lists works for this.**" + (f" You can use {either(list(map(link, others)))} instead." if others else ""))
        if "Finding it" in TEXTS[name]["parts"]: out.append(TEXTS[name]["parts"]["Finding it"])
    sep, unsure = [w for w in off if w in SEPARATE], [w for w in off if w not in SEPARATE]
    if sep: out.append(f"The game places **{listed(sep)}** separately from normal scrap, so the table doesn't count {'it' if len(sep) == 1 else 'them'}." if top else f"The game places **{listed(sep)}** separately from normal scrap, so there's no average for {'it' if len(sep) == 1 else 'them'} here.")
    if unsure:
        one = len(unsure) == 1
        out.append(f"**{listed(map(link, unsure))}** {'isn' if one else 'aren'}'t on any moon's normal scrap list, so {'it isn' if one else 'they aren'}'t counted here. The game may place {'it' if one else 'them'}, or make {'it' if one else 'them'} drop, in another way. We haven't confirmed how.")
    out.append(MOON_NOTE)
    return "\n\n".join(out), dict(wanted=wanted, not_on_lists=off, placed_separately=sep, unsure=unsure, top=top, best_free=free)


def stock_text(g):
    return f"""If the host turns on `BuyStockVersion` (off by default), and the game's store sells the {g['vanilla']}, `CRD STORE` also sells a **{g['vanilla']} (stock)**. It's a separate item and has no upgrades of its own. It costs the game's normal price, which comes from the game.""" + \
        (" There's one exception. Lockpicker upgrades speed up every lock being picked, so a (stock) Lockpicker is faster too." if g["id"] == "v_lockpicker" else f" It doesn't get {g['vanilla']} upgrades" + (", because it has a different name" if g["id"] != "v_shotgun" else ", except for holding more shells. That upgrade works on every Shotgun") + ".") + \
        f" It isn't the normal {g['vanilla']}, so the recipe doesn't include it by name."


def TEXTS_FOR(name):
    kind, _, f = PAGES[name]
    if name in TEXTS: return TEXTS[name]
    t = TEXTS.get("@" + kind)
    if not t: raise Stop(f"wiki_items_text.md has no text for {name}")
    k = f["kind"]
    makes = [g["name"] for g in direct(name, True)]
    fill = lambda s: s.replace("{creature}", k["name"]).replace("{item}", name).replace("{makes}", listed(map(link, makes))).replace("{names}", ", ".join(f"`{e}`" for e in k["enemy"]))
    return dict(code=t["code"], parts={h: fill(p) for h, p in t["parts"].items()})


def picture(name):
    """Every item page needs a picture. tools/wiki_pictures.py makes them, and this file says what to show."""
    with open(os.path.join(ROOT, "tools", "wiki_pictures.json"), encoding="utf-8") as f: p = json.load(f).get(name)
    shown = [p] + ([p["in_use"]] if p and "in_use" in p else [])
    if not p or not all(os.path.exists(os.path.join(ROOT, x["file"])) for x in shown): raise Stop(f"{name} needs a picture: run tools/wiki_pictures.py")
    return "".join(f"![{x['alt']}](https://raw.githubusercontent.com/9-7-8/company-rnd/master/{x['file']})\n\n*{x['caption']}*\n\n" for x in shown)


def page(name):
    kind, g, f = PAGES[name]
    text = TEXTS_FOR(name)["parts"]
    for need in ("What it does", "How to use it", "How it works with other things"):
        if not text.get(need): raise Stop(f'wiki_items_text.md: {name} needs "{need}"')
    rows, facts = facts_for(name, kind, g, f)
    data = dict(type=kind, file=file_for(name), id=g["id"] if g else None, facts=facts)
    # passive upgrades aren't items any more (permanent once researched, 2026-12-05): no kit picture
    out = [f"# {name}", SPOILER, "## What it does\n" + ("" if kind == "wearable" else picture(name)) + text["What it does"], "## At a glance\n" + table(["", "Default"], rows)]
    get = "\n\n".join(x for x in (how_to_get(name, kind, g, f), text.get("How to get it")) if x)
    if get: out.append("## How to get it\n" + get)
    found = []
    if g:
        found = accepts(g, *BENCH)
        data["accepts"] = found
        out.append("## What you can research it with\n" + accepts_text(g, found))
    else:
        makes = direct(name, True)
        data["researches_into"] = [dict(gear=name_of(x), id=x["id"], named=lists(x, name), tags=sorted(set(tags_why(name, True)) & set(x["tags"])), paths=["repair"] if x["id"] == "robot" else paths(x)) for x in makes]
        out.append("## What you can research it with\n**You can't research or upgrade this item.** You find or collect it, then use it to research other things.")
        why = tags_why(name, True)
        rows2 = [[link(name_of(x)) if x["id"] != "robot" else "[A new robot](Robots.md)", cap("; ".join((["named in the recipe"] if lists(x, name) else []) + [f"tag `{t}`: {why[t]}" for t in x["tags"] if t in why])),
                  ways_text(x, ["repair"] if x["id"] == "robot" else (["unlock"] if not x["vanilla"] else []) + paths(x)), f"{link(name_of(gear_by_id(x['requires'])))}" if x["requires"] else "Nothing"] for x in makes]
        out.append("## What it researches into\n" + table(["Makes", "Why it works", "Works for", "Unlock first"], rows2))
    if MOON:
        m, data["best_moons"] = moons_text(name, g, f, found)
        out.append("## Best moons\n" + m)
    out.append("## How to use it\n" + text["How to use it"])
    if g:
        data["paths"], parts = {}, []
        for p in paths(g):
            t, data["paths"][p] = path_table(g, p); parts.append(t)
        intro = "These tables use the default settings. *Pieces* means accepted items. Each finished bench project uses one piece, and each path counts its own pieces. If a cell says *(no change)*, rounding or a limit means that number is the same as on the level before."
        out.append("## Upgrade paths\n" + intro + "\n\n" + "\n\n".join(parts))
    else: out.append("## Upgrade paths\n**This item has no upgrade paths.** *At a glance* shows its value and weight, and *What it researches into* shows what it's for.")
    out.append("## How it works with other things\n" + text["How it works with other things"])
    if kind == "vanilla": out.append("## The (stock) version\n" + stock_text(g))
    if text.get("Good to know"): out.append("## Good to know\n" + text["Good to know"])
    over, title = facts_over(name, kind)
    rel = [f"- [{title}]({over})", "- [All items](All-Items.md)", "- [Research](Research.md)", "- [Scrap list](Scrap-List.md)"]
    if text.get("Related pages"): rel += text["Related pages"].splitlines()
    out.append("## Related pages\n" + "\n".join(dict.fromkeys(rel)))
    body = "\n\n".join(out) + "\n"
    return body, data


def facts_over(name, kind):
    if name in EXTRA_OVERVIEW: return EXTRA_OVERVIEW[name], "Robots"
    over = next(p for t, p, _ in TYPES if t == kind)
    return over, {"Wearable-Gear.md": "Passive upgrades", "Usable-Gear.md": "Usable gear", "Specimens.md": "Specimens", "Weapons.md": "Weapons", "Upgrading-Vanilla-Items.md": "Upgrading vanilla items", "Research.md": "Research", "The-Company-Base.md": "The Company base"}[over]


def all_items():
    out = ["# All items", SPOILER, f"There are {len(PAGES)} item pages. They cover everything new that Company R&D adds for players to collect, carry, wear or place, and every vanilla item it can upgrade. "
           "Each page has what the item does, what you can research it with and its upgrade tables. If it can't be researched or upgraded, the page says what it's for instead."]
    for kind, over, title in TYPES:
        mine = sorted((n for n, (k, _, _) in PAGES.items() if k == kind), key=str.lower)
        _, label = facts_over(mine[0], kind)
        out.append(f"## {title}\nOverview: [{label}]({over})\n\n" + "\n".join(f"- {link(n)}" + (f" (see also [Robots]({EXTRA_OVERVIEW[n]}))" if n in EXTRA_OVERVIEW else "") for n in mine))
    out.append("## Things that share a page\n- **Kits** (from older saves, before passive upgrades became permanent) are on their passive upgrade's page.\n- **(Stock) versions** are on their vanilla item's page. They're off by default and have no upgrade paths.\n"
               "- **Anything that appears when you use an item** is on that item's page. This includes burning flares, clouds, puddles and placed mines. You can't pick these up again.\n"
               "- **Robots and their benches** aren't carried items. See [Robots](Robots.md).")
    return "\n\n".join(out) + "\n"


def wiki_tool():
    spec = importlib.util.spec_from_file_location("wiki_tool", os.path.join(TOOLS, "wiki.py"))
    mod = importlib.util.module_from_spec(spec); spec.loader.exec_module(mod)
    return mod


def pages_json(old):
    """pages.json with the item pages brought up to date. Everything else stays the same, and pages keep their numbers."""
    slug = wiki_tool().slug
    ids = {p["file"]: p.get("id") for p in old["pages"]}
    rest = [p for p in old["pages"] if not p["file"].startswith("Item-")]
    items = sorted((dict(file=file_for(n), title="Item: " + n, id=ids.get(file_for(n))) for n in PAGES), key=lambda p: slug(p["title"]))
    return {**old, "pages": rest + items}


# ---------------- is everything explained? ----------------
NOT_FOR_PLAYERS = re.compile(r"^(SelfTest\w*|TestLog|NoTestLogInRelease|DebugCommands|Api)\.cs$")
SINKS = re.compile(r'''(DisplayTip\(|Tips\.(?:Show|About)\(|NoticeAll\(|\b[Tt]ext = |\b[Pp]rompt = |\bwhy = |\btips = |\btoolTips = |\bNode\(|\bLine\(|\bAppend(?:Line)?\(|StringBuilder\(|\bstring (?:no|problem|label|what|more) = |\b(?:what|label) = |\b(?:text|footer)\.text = '''
                   r'''|\bt\.text = |\bAdd\("\w+", |\b(?:lines|secs|parts|list|rows)\.Add\(|\bsubText = |\bconst string line = |\bheaderText = |\breturn (?=[^;]*"[^"]*[A-Za-z]{2}[^"]*")|\bTerminalMenu\.Open\(|\bat = |=>\s)''')
ALWAYS = re.compile(r"DisplayTip\(|Tips\.(?:Show|About)\(|NoticeAll\(|\bText = |\b[Pp]rompt = ")   # these count in any file
INSIDE = {"factory", "cloak", "repair", "duration", "yield", "cooldown", "unlock", "ss", "[numberOfItemsOnRoute]", "[{fallback}]", "[{s.Split('|')[0].Trim()}]"}   # text players never see by itself
LOGS = re.compile(r"\b(?:TestLog\.Log|(?:Plugin\.)?Log(?:ger)?\.Log\w+|Shader\.Find|LayerMask\.\w+|LoadAsset<\w+>|AccessTools\.\w+|FindAction|transform\.Find|new Request|HasProperty|Set(?:Color|Texture)|GetTexture|GetColor)\s*\(")
MESSAGE_FILES = ["Catalog.cs", "Codex.cs", "EffectsHud.cs", "GearEffects.cs", "Research.cs", "ResearchHints.cs", "Runner.cs", "Shop.cs", "Specimens.cs",
                 "TerminalCommands.cs", "TerminalMenu.cs", "TrapItems.cs", "UsableItems.cs", "Weapons.cs", "BrokenRobotItem.cs",
                 # split out of the files above (2026-12-03), so the same text is looked at
                 "StealthPatches.cs", "Wayfinder.cs", "Delivery.cs", "Kits.cs", "Keys.cs", "MenuInputPatches.cs",
                 "GearItem.cs", "GearUse.cs", "SpawnedHeightPatch.cs", "ExactCharge.cs"]


def blank_logs(text):
    """Takes out calls whose text isn't for players, such as log lines."""
    out, at = [], 0
    while m := LOGS.search(text, at):
        out.append(text[at:m.start()]); at = closing(text, m.end() - 1) + 1
    return "".join(out) + text[at:]


def message_end(text, i, one_value):
    while i < len(text):
        c = text[i]
        if c == '"':
            i += 1
            while i < len(text) and text[i] != '"': i += 2 if text[i] == "\\" else 1
        elif c in "({[": i = closing(text, i)
        elif c in ")}];" or (c == "," and one_value): return i
        i += 1
    return i


def worded(s): return bool(re.search(r"[A-Za-z]{2}", s))

def messages():
    """Text the mod can show players: ["File.cs: the text"]. Codex notes and item descriptions are data, so they're left out
    (the item pages cover what each item does)."""
    out = []
    for f in sorted(x for x in families() if not NOT_FOR_PLAYERS.match(x)):
        text = cs(f)
        if f == "Codex.cs": text = text[:text.index("> Lore =")] + text[text.index("string For("):]
        if f == "Catalog.cs": text = source("Catalog.cs:Catalog.Summary")
        text, last = blank_logs(text), -1
        for m in SINKS.finditer(text):
            if m.start() < last: continue
            if f not in MESSAGE_FILES and not ALWAYS.match(m[0]): continue
            if m[0].startswith("=>") and f not in ("Research.cs", "Runner.cs", "Codex.cs"): continue
            end = message_end(text, m.end() if m[0][-1] != "(" else m.end() - 1, m[0].lower() == "text = ")
            if m[0][-1] == "(": end = closing(text, m.end() - 1)
            found = [x for x in quoted(text[m.start():end]) if worded(x)]
            if found and " / ".join(found) not in INSIDE: out.append(f"{f}: " + " / ".join(found)); last = end
    return list(dict.fromkeys(out))


def sentence_text():
    """Every bit of text that looks like a sentence, to check nothing's missing from messages()."""
    out = set()
    for f in MESSAGE_FILES:
        text = cs(f)
        if f == "Codex.cs": text = text[:text.index("> Lore =")] + text[text.index("string For("):]
        if f == "Catalog.cs": text = source("Catalog.cs:Catalog.Summary")
        for x in quoted(blank_logs(text)):
            if worded(x) and " " in x.strip(): out.add((f, x))
    return out


def all_settings():
    """["Section/Setting"] for every setting the mod has."""
    out = [f"{a}/{b}" for a, b in re.findall(r'c\.Bind\("([^"]+)", "(\w+)",', cs("Cfg.cs"))]
    if len(out) != cs("Cfg.cs").count("c.Bind("): raise Stop("Cfg.cs: some settings couldn't be read")
    binds = len(re.findall(r"\bc\.Bind\(", cs("Rules.cs")))
    if binds != 4: raise Stop(f"Rules.cs makes settings in {binds} places, not 4: update all_settings() in tools/wiki_items.py")
    for g in GEAR:
        section = f"Vanilla - {g['vanilla']}" if g["vanilla"] else f"Gear - {g['name']}"
        out.append(section + "/Enabled")
        out += [f"{section}/{cap(p)}{s}" for p in paths(g) for s in ("Gain", "CostCurve")]
    return out + ["Scrap and specimens/" + f["name"] for f in FOUND]


def terminal_pages():
    text = source("TerminalCommands.cs:TerminalCommands.Page") + source("TerminalCommands.cs:TerminalCommands.Parse")
    found = re.findall(r'\bcase "(\w+)":', text) + re.findall(r'\bsub == "(\w+)"', text) + [x.strip() + " <name>" for x in re.findall(r'\.StartsWith\("(\w+ )"\)', text)]
    found += [x for x in re.findall(r'"(confirm|deny)"\.StartsWith', text)] + (["(the list of pages)"] if "default:" in text else [])
    return list(dict.fromkeys(found))


def coverage_problems():
    """tools/wiki_coverage.json has to list every setting, terminal page and message, and the page that explains it."""
    raw = read(COVERAGE)
    if raw is None: return ["tools/wiki_coverage.json is missing"]
    try: cov = json.loads(raw)
    except ValueError as e: return [f"tools/wiki_coverage.json can't be read: {e}"]
    bad = []
    for kind, real in (("settings", all_settings()), ("terminal", terminal_pages()), ("messages", messages())):
        have = cov.get(kind, {})
        bad += [f"wiki_coverage.json doesn't list this from the code ({kind}): {x}" for x in real if x not in have]
        bad += [f"wiki_coverage.json lists something that isn't in the code ({kind}): {x}" for x in have if x not in real]
        for x, pg in have.items():
            text = read(os.path.join(WIKI, pg)) if re.fullmatch(r"[\w-]+\.md", pg or "") else None
            if text is None: bad.append(f"wiki_coverage.json: there's no page called {pg} (for {x})")
            elif kind == "settings" and (f"`{x.split('/')[0]}`" not in text and f"| {x.split('/')[0]} |" not in text or x.split("/")[1] not in text and not re.search(r"(Gain|CostCurve)$", x)): bad.append(f"{pg} doesn't mention the setting {x}")
    return bad


# ---------------- pages with numbers made here ----------------
def planning():
    """Planning-Your-Research.md: the text is in tools/wiki_planning_text.md, and its {{TABLES}} are made here."""
    text = read(PLANNING)
    if text is None: raise Stop("tools/wiki_planning_text.md is missing")
    gear = [g for g in GEAR if g["id"] != "robot"]
    def first(g): return gear_by_id(g["requires"]) if g["requires"] else None
    special = {k["item"] for k in KINDS}
    tree = []
    for g in gear:
        only_specimen = bool(g["items"]) and not g["tags"] and all(i in special for i in g["items"])
        if not g["requires"] and not only_specimen: continue
        if only_specimen: way, n, days = f"Unlock the [Specimen Jar]({file_for('Specimen Jar')}), get one, then use it to get {listed(map(link, g['items']))}. Research that to unlock {link(g['name'])}.", 2, 2
        else:
            chain, x = [g], g
            while first(x): x = first(x); chain.append(x)
            way, n, days = "Unlock " + ", then ".join(link(c["name"]) for c in reversed(chain)) + ".", len(chain), len(chain)
        need = link("Specimen Jar") + " and " + listed(map(link, g["items"])) if only_specimen else link(first(g)["name"])
        tree.append([link(g["name"]), need, way, n, days])
    T = {"OPENS": table(["To unlock", "You need first", "Shortest way", "Fewest pieces", "Fewest deadline days"], tree)}

    levels, robots = (1, 3, 5, 10), (1, 2, 4)
    def total(path, level): return sum(pieces(s) for s in range(1, step_for(path, level) + 1))
    T["TOTALS"] = table(["Path", "Level", "Pieces"] + [f"Deadline days with {r} robot{'s' if r > 1 else ''}" for r in robots],
                        [[title, l, f"{total(p, l):,}"] + [f"{math.ceil(total(p, l) / r):,}" for r in robots] for p, title in (("effect", "Effect"), ("duration", "Duration, yield or cooldown")) for l in levels])
    def capped(g, p):
        l = SET["start_effect"] if p == "effect" else SET["start_duration"]
        while l < 60 and can_go_past(g, p, l): l += 1
        return l if l < 60 else None
    rows, caps = [], []
    for kind, _, _ in TYPES:
        for n, (k, g, _) in PAGES.items():
            if k != kind or not g: continue
            cells = []
            for p in paths(g):
                c = capped(g, p)
                if c is not None: caps.append([link(n), PATH_NAME[p], c, f"{total(p, c):,}"])
                cells.append(PATH_NAME[p] + (f" (up to level {c})" if c is not None else ""))
            cells2 = []
            for p in paths(g):
                c = capped(g, p)
                cells2 += [f"{PATH_NAME[p]}: " + ", ".join(f"{total(p, l):,}" if c is None or l <= c else "-" for l in levels)]
            rows.append([link(n), 0 if g["vanilla"] else 1, "; ".join(cells), "; ".join(cells2)])
    T["ITEMS"] = table(["Item", "Unlock", "Paths", "Pieces to reach levels 1, 3, 5 and 10"], rows)
    T["CAPS"] = table(["Item", "Path", "Last level", "Total pieces"], caps)
    same = []
    for n, (k, g, _) in PAGES.items():
        if not g: continue
        for p in paths(g):
            data = path_table(g, p)[1]["levels"]
            for l, d in data.items():
                if d["no_change"]: raise Stop(f"{n}: {p} level {l} changes nothing. Planning-Your-Research says no level does that, so update it.")
            cols = {}
            for l, d in data.items():
                for key in d["unchanged"]: cols.setdefault(key, []).append(int(l))
            titles = {c["key"]: c["title"] for c in results(g, p, SET["start_effect"] if p == "effect" else 0)[0]}
            for key, ls in cols.items(): same.append([link(n), PATH_NAME[p], titles[key], ", ".join(map(str, ls))])
    T["SAME"] = table(["Item", "Path", "Number that doesn't change", "Levels where it's the same as the level before"], same)
    endless = [g for g in GEAR if open_ended(g)]
    T["ENDLESS"] = listed([link(name_of(g)) if g["id"] != "robot" else "[robot repair](Robots.md)" for g in endless])
    wanted = []
    for n, kind, is_scrap in BENCH[0]:
        uses_ = direct(n, True)
        wanted.append((n, uses_, sum(1 if g["id"] == "robot" else len(paths(g)) + (0 if g["vanilla"] else 1) for g in uses_)))
    wanted.sort(key=lambda w: (-len(w[1]), -w[2], w[0]))
    if any(not any(open_ended(g) for g in w[1]) for w in wanted): raise Stop("some scrap has no project that never runs out: update Planning-Your-Research")
    makes = lambda gs: ", ".join(link(name_of(g)) if g["id"] != "robot" else "[Robot repair](Robots.md)" for g in gs)
    T["WANTED"] = table(["Scrap", "Items it helps make or upgrade", "Projects altogether", "What they are"], [[link(n), len(gs), c, makes(gs)] for n, gs, c in wanted if len(gs) >= 3])
    one = [w for w in wanted if len(w[1]) == 1]
    T["ONLYONE"] = table(["Scrap", "The only thing it's for"], sorted([[link(n), makes(gs)] for n, gs, c in one], key=lambda r: (r[1], r[0])))
    used = set(re.findall(r"\{\{(\w+)\}\}", text))
    if used != set(T): raise Stop(f"wiki_planning_text.md: these tables are missing or unknown: {', '.join(sorted(used ^ set(T)))}")
    return re.sub(r"\{\{(\w+)\}\}", lambda m: T[m[1]], text).rstrip() + "\n"


# ---------------- putting it together ----------------
def setup():
    global KINDS, SET, GEAR, FOUND, GUESS, WORDS, FILLER, PATCHES, VANILLA, SPECIAL, BENCH, PAGES, TEXTS, MOON, DEFAULT_WAIT, SPREAD_OFF, SPREAD_ON
    DEFAULT_WAIT = number("GearDef.cs", r"float Cooldown = ([\d.]+)f;")
    KINDS, SET = load_kinds(), load_settings()
    if SET["enabled"] != "true" or SET["items_on"] != "true" or SET["extra_tags"] or SET["gain"] <= 0: raise Stop("some items, paths or extra tags are different by default now, and tools/wiki_items.py doesn't allow for that")
    if SET["stock"] != "false": raise Stop("BuyStockVersion has a new default: update the text in tools/wiki_items.py")
    GEAR = load_gear()
    FOUND = load_found()
    GUESS, WORDS = dictionary("Catalog.cs", "guessWords"), dictionary("ScrapMatch.cs", "wordTags")
    FILLER = set(quoted(source("ScrapMatch.cs:ScrapMatch.filler"))); SPECIAL = set(quoted(source("ScrapMatch.cs:ScrapMatch.special")))
    VANILLA = load_vanilla()
    raw = json.load(open(os.path.join(CODE, "Resources", "scrap_patches.json"), encoding="utf-8"))
    PATCHES = {norm(k): v.split() for mod in raw.values() for k, v in mod.items()}
    for g in GEAR:
        if g["id"] != "robot" and "effect" in paths(g) and g["id"] not in EFFECT: raise Stop(f"{g['name']} is new and has an effect path: add its formula to tools/wiki_items.py")
        if g["vanilla"] and ("duration" in g["tracks"] and g["id"] != "v_shotgun" and g["id"] not in VDURATION or "cooldown" in g["tracks"] and g["id"] not in VCOOLDOWN): raise Stop(f"{g['name']}: say what its duration or cooldown path changes (VDURATION, VCOOLDOWN)")
    MOON = load_moons()
    # everything that could go on a bench, with no other mods: (name, where it's listed, does the game call it scrap?)
    scrap = [(n, "scrap", True) for n, _, _ in VANILLA] + [(f["name"], "scrap", True) for f in FOUND if f["spawn_weight"]]
    known = {norm(n) for n, _, _ in scrap}
    for m in (MOON or {"moons": []})["moons"]:   # scrap in the game's own lists that the mod's list doesn't have
        for s in m["scrap"]:
            if norm(s["item"]) not in known: known.add(norm(s["item"])); scrap.append((s["item"], "scrap", True))
    others = [(f["name"], "collected", True) for f in FOUND if not f["spawn_weight"]]
    for n in [g["vanilla"] for g in GEAR if g["vanilla"]] + [i for g in GEAR for i in g["items"]]:
        if norm(n) not in known | {norm(o[0]) for o in others}: others.append((n, "item", False))
    others += [(n, "hidden", False) for n in HIDDEN]
    for n, _, is_scrap in scrap + others:
        if is_scrap: check_no_closest_match(n)
    BENCH = (scrap, others)
    SPREAD_OFF, SPREAD_ON = spread([n for n, _, is_scrap in scrap + others if is_scrap])
    TEXTS = load_text()
    PAGES = page_list()
    used = set(PAGES) | {"@specimen", "@sample"}
    for t in TEXTS:
        if t not in used: raise Stop(f"wiki_items_text.md: there's no item called {t}")
        wrong = set(TEXTS[t]["parts"]) - set(HEADINGS) - {"Effect path", "Finding it"}
        if wrong: raise Stop(f"wiki_items_text.md: {t} has headings that aren't used: {', '.join(wrong)}")


def all_specs():
    out = {k: "formulas: " + ", ".join(v) for k, v in PYTHON.items()}
    for p, t in TEXTS.items():
        for c in t["code"]: out[c] = (out[c] + "; " if c in out else "") + f"text: {p}"
    for p, specs in json.loads(read(PAGE_CODE) or "{}").items():
        for c in specs: out[c] = (out[c] + "; " if c in out else "") + f"page: {p}"
    return out


def check_hashes():
    saved = json.load(open(HASHES, encoding="utf-8")) if os.path.isfile(HASHES) else {}
    bad = []
    for spec, who in sorted(all_specs().items()):
        now = digest(spec)
        if saved.get(spec) != now: bad.append(f"  {spec}  {'has changed' if spec in saved else 'is new here'}  ({who})")
    if bad: raise Stop("C# that the pages copy or describe has changed, or hasn't been approved yet:\n" + "\n".join(bad) +
                       "\nCheck the formulas and text against the C#, fix them if needed, then run:  python -I tools/wiki_items.py approve <name>...")


def approve(which):
    specs = all_specs()
    for w in which:
        if w not in specs: raise Stop(f"{w} isn't used by the pages")
    saved = json.load(open(HASHES, encoding="utf-8")) if os.path.isfile(HASHES) else {}
    saved = {k: v for k, v in saved.items() if k in specs}
    for w in which: saved[w] = digest(w)
    write(HASHES, json.dumps(saved, indent=1, sort_keys=True) + "\n")
    print(f"approved {len(which)}; {len(specs) - len(saved)} still to approve")


def write(path, text): open(path, "w", encoding="utf-8", newline="\n").write(text)
def read(path): return open(path, encoding="utf-8").read() if os.path.isfile(path) else None


def make():
    files, items = {}, {}
    for n in PAGES:
        text, items[n] = page(n)
        files[os.path.join(WIKI, file_for(n))] = text
    files[os.path.join(WIKI, "All-Items.md")] = all_items()
    files[os.path.join(WIKI, "Planning-Your-Research.md")] = planning()
    old = json.load(open(os.path.join(WIKI, "pages.json"), encoding="utf-8"))
    files[os.path.join(WIKI, "pages.json")] = json.dumps(pages_json(old), indent=1, ensure_ascii=False) + "\n"
    data = dict(about="Made by tools/wiki_items.py: every number in the item pages. Don't edit it. Game numbers still need comparing with the real game.", version=SET["version"], default_settings=SET,
                moons=dict(game=MOON["game"], amount_multiplier=MOON["amount_multiplier"]) if MOON else None, items=items)
    files[OUT] = json.dumps(data, indent=1, ensure_ascii=False) + "\n"
    return files


def link_problems(files):
    """Each overview page has to link to its items, and Home to All-Items."""
    bad = []
    for n, (kind, _, _) in PAGES.items():
        for over in {facts_over(n, kind)[0]} | ({"Research.md"} if kind == "scrap" else set()):
            if f"]({file_for(n)})" not in (read(os.path.join(WIKI, over)) or ""): bad.append(f"{over} doesn't link to {file_for(n)}")
    if "](All-Items.md)" not in (read(os.path.join(WIKI, "Home.md")) or ""): bad.append("Home.md doesn't link to All-Items.md")
    if not any(p["file"] == "All-Items.md" for p in json.loads(files[os.path.join(WIKI, "pages.json")])["pages"]): bad.append("All-Items.md isn't in pages.json")
    return bad


def main():
    what = args[0] if args else ""
    if what not in ("build", "check", "approve") or (what != "approve" and len(args) > 1) or (what == "approve" and len(args) < 2): sys.exit(__doc__)
    setup()
    if what == "approve": return approve(args[1:])
    check_hashes()
    files = make()
    extra_pages = [f for f in os.listdir(WIKI) if re.fullmatch(r"Item-.*\.md", f) and os.path.join(WIKI, f) not in files]
    no_moons = "tools/wiki_moons.json isn't there yet, so the item pages don't have their Best moons section."
    if what == "build":
        for path, text in files.items(): write(path, text)
        for f in extra_pages: os.remove(os.path.join(WIKI, f)); print(f"removed {f}: there's no item for it now")
        print(f"made {len(PAGES)} item pages, All-Items.md, Planning-Your-Research.md, pages.json and wiki_items.json")
        for b in link_problems(files) + coverage_problems(): print("PROBLEM", b)
        if not MOON: print("SKIPPED:", no_moons)
        return
    bad = [f"{os.path.relpath(p, ROOT)} is out of date" if read(p) is not None else f"{os.path.relpath(p, ROOT)} is missing" for p, t in files.items() if read(p) != t]
    bad += [f"wiki/{f} has no item" for f in extra_pages] + link_problems(files) + coverage_problems()
    if not MOON: bad.append(no_moons + " Add it, then run build.")
    for b in bad: print("PROBLEM", b)
    print(f"{len(PAGES)} item pages, {len(all_specs())} pieces of C# unchanged, {len(bad)} problems")
    if bad: sys.exit(1)


if __name__ == "__main__":
    try: main()
    except Stop as e:
        print("STOPPED:", e)
        sys.exit(2)
