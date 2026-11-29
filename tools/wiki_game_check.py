"""python -I tools/wiki_game_check.py <folder with game.json from the wiki test>
Compares the wiki's numbers (wiki_items.json and wiki_moons.json) with what the real game said in the wiki test.
It doesn't use wiki_items.py, which made those numbers. First it tests itself on changed copies of the game's numbers.
Prints each difference, and exits 1 if there are any."""
import copy, json, os, sys

HERE = os.path.dirname(os.path.abspath(__file__))
ADDED = {"Broken teleporter core": 12, "Cracked jetpack thruster": 14, "Broken robot": 8}   # checked by wiki_items.py too


def load(p):
    with open(p, encoding="utf-8-sig") as f: return json.load(f)


def near(a, b, eps=0.0051):
    return abs(float(a) - float(b)) <= eps


def compare(items, moons, game):
    """Returns (differences, how many of each kind were compared)."""
    bad, n = [], {"paths": 0, "levels": 0, "prices": 0, "accepts": 0, "details": 0, "moons": 0}
    gear = {g["id"]: g for g in game["gear"]}
    wiki_ids = {v["id"]: name for name, v in items.items() if v["id"]}
    for i in sorted(set(gear) ^ set(wiki_ids)): bad.append(f"{i}: only in {'the game' if i in gear else 'the wiki'}")

    for i in sorted(set(gear) & set(wiki_ids)):
        name, g, w = wiki_ids[i], gear[i], items[wiki_ids[i]]
        f = w["facts"]
        if sorted(g["tracks"]) != sorted(f["upgrade_paths"]) and not set(f["upgrade_paths"]) <= set(g["tracks"]):
            bad.append(f"{name}: paths are {sorted(f['upgrade_paths'])} in the wiki, {sorted(g['tracks'])} in the game")
        # a path the wiki doesn't list must be one that can't be researched: an effect that's already at its cap
        for t in set(g["tracks"]) - set(f["upgrade_paths"]):
            if not (t == "effect" and g["max_effect"] == 1): bad.append(f"{name}: the wiki doesn't have the {t} path")
        if "base_price" in f:
            n["prices"] += 1
            if g["price"] != f["base_price"]: bad.append(f"{name}: costs {f['base_price']} in the wiki, {g['price']} in the game")
        if f.get("requires", None) != g["requires"] and "requires" in f:
            want = f["requires"]
            if not (isinstance(want, str) and items.get(want, {}).get("id") == g["requires"]): bad.append(f"{name}: needs {want} in the wiki, {g['requires']} in the game")
        if "wait_seconds" in f and not near(f["wait_seconds"], g["wait"]): bad.append(f"{name}: wait {f['wait_seconds']} / {g['wait']}")
        if "battery_percent_per_shot" in f and not near(f["battery_percent_per_shot"], g["battery"] * 100): bad.append(f"{name}: battery {f['battery_percent_per_shot']} / {g['battery']}")
        if "uses" in f and f["uses"] != g["uses"]: bad.append(f"{name}: uses {f['uses']} / {g['uses']}")
        for track, path in w.get("paths", {}).items():
            n["paths"] += 1
            for lv, row in path["levels"].items():
                real = g["levels"].get(lv)
                if real is None or track not in real: bad.append(f"{name} {track} {lv}: the game has no such level"); continue
                n["levels"] += 1
                cost = real.get("cost_" + track, 0)
                if row["pieces"] != cost: bad.append(f"{name} {track} {lv}: takes {row['pieces']} pieces in the wiki, {cost} in the game")
                r, v = row["results"], real[track]
                if track == "effect" and str(row["bench"]) != str(v): bad.append(f"{name} effect {lv}: {row['bench']!r} in the wiki, {v!r} in the game")
                if track == "cooldown":
                    if "shots_per_charge" in r:
                        if r["shots_per_charge"] != v: bad.append(f"{name} cooldown {lv}: {r['shots_per_charge']} shots / {v}")
                    elif "wait_seconds" in r:
                        if not near(r["wait_seconds"], v): bad.append(f"{name} cooldown {lv}: {r['wait_seconds']} s / {v}")
                    elif "time_percent" in r:
                        if not near(r["time_percent"], v * 100): bad.append(f"{name} cooldown {lv}: {r['time_percent']}% / {v * 100}")
                if track == "duration":
                    if "lasts_times" in r:
                        if not near(r["lasts_times"], v): bad.append(f"{name} duration {lv}: {r['lasts_times']}x / {v}")
                    elif "shells" in r:
                        if r["shells"] != int(v): bad.append(f"{name} duration {lv}: {r['shells']} shells / {v}")
                    elif str(row["bench"]) != str(v): bad.append(f"{name} duration {lv}: {row['bench']!r} / {v!r}")
                    if "price_credits" in r:
                        n["prices"] += 1
                        if r["price_credits"] != real["price"]: bad.append(f"{name} duration {lv}: {r['price_credits']} credits / {real['price']}")
                if track == "yield":
                    per = r.get("per_purchase", r.get("shotguns_per_purchase"))
                    if per is not None and per != v: bad.append(f"{name} yield {lv}: {per} at a time / {v}")

    # What each real item can research, both ways. Robots aren't gear pages (the Robots page covers repairs).
    for name, w in items.items():
        if not w["id"]: continue
        want = {a["item"] for a in w["accepts"]}
        # older results don't have the bench's own rule. It turns down this mod's gear and kits, so leave those out
        ours = {n for n, v in items.items() if v["type"] in ("usable", "specimen gear", "wearable") or v["facts"].get("battery_percent_per_shot") or n in ("Breaching Hammer", "Portable Mine", "Frag Grenade")}
        takes = lambda x, a: a["bench"] if "bench" in a else x not in ours and x not in {n + " kit" for n in ours}
        real = {x for x, a in game["accepts"].items() if w["id"] in a["names"] and takes(x, a)}
        n["accepts"] += len(want | real)
        for x in sorted(want - real): bad.append(f"{name}: the wiki says {x} works, but the game says it doesn't")
        for x in sorted(real - want): bad.append(f"{name}: {x} works in the game, but isn't in the wiki")

    for name, w in items.items():
        f, d = w["facts"], game["details"].get(name)
        for key, get in (("value", lambda d: [d["minValue"], d["maxValue"]]), ("item_weight", lambda d: d["weight"]), ("two_handed", lambda d: d["two_handed"]), ("conductive", lambda d: d["conductive"])):
            if key not in f: continue
            if d is None: bad.append(f"{name}: the game has no item with this name"); break
            n["details"] += 1
            a, b = f[key], get(d)
            if (key == "item_weight" and not near(a, b, 0.0006)) or (key != "item_weight" and a != b): bad.append(f"{name}: {key} is {a} in the wiki, {b} in the game")
        if d and d["copies"] != 1 and w["type"] != "vanilla": bad.append(f"{name}: the game has {d['copies']} items with this name")

    real_moons = {m["scene"]: m for m in game["moons"]}
    for m in moons["moons"]:
        r = real_moons.get(m["scene"])
        if r is None: bad.append(f"{m['name']}: not in the game"); continue
        n["moons"] += 1
        total = {}
        for s in r["scrap"]: total[s["item"]] = total.get(s["item"], 0) + s["rarity"]
        want = {}
        for s in m["scrap"]: want[s["item"]] = want.get(s["item"], 0) + s["rarity"]
        for k, v in ADDED.items(): want[k] = want.get(k, 0) + v
        want, total = ({k: v for k, v in x.items() if v} for x in (want, total))
        if want != total:
            diff = [f"{k}: wiki {want.get(k, 0)}, game {total.get(k, 0)}" for k in sorted(set(want) | set(total)) if want.get(k, 0) != total.get(k, 0)]
            bad.append(f"{m['name']}: scrap chances differ ({'; '.join(diff[:6])}{'...' if len(diff) > 6 else ''})")
        if [m["min_scrap"], m["max_scrap"]] != [r["min"], r["max"]]: bad.append(f"{m['name']}: scrap {m['min_scrap']}-{m['max_scrap']} / {r['min']}-{r['max']}")
        if sorted((b["type"], b["rarity"]) for b in m["buildings"]) != sorted((b["type"], b["rarity"]) for b in r["buildings"]): bad.append(f"{m['name']}: buildings differ")
    if moons["amount_multiplier"] != game["amount_multiplier"]: bad.append(f"amount multiplier {moons['amount_multiplier']} / {game['amount_multiplier']}")
    for k, v in n.items():
        if v == 0: bad.append(f"nothing was compared for {k}")
    return bad, n


def selftest(items, moons, game):
    """Each change must add a difference. Uses the real results, so a check that compares nothing can't pass."""
    base = set(compare(items, moons, game)[0])

    def caught(change):
        g = copy.deepcopy(game)
        change(g, {x["id"]: x for x in g["gear"]})
        return len(set(compare(items, moons, g)[0]) - base) > 0

    def item_of(g, gear_id):
        return next(x for x, a in g["accepts"].items() if gear_id in a["names"])

    tests = {
        "a piece cost": lambda g, b: b["arc"]["levels"]["5"].__setitem__("cost_effect", 999),
        "effect text": lambda g, b: b["arc"]["levels"]["5"].__setitem__("effect", "nothing"),
        "shots per charge": lambda g, b: b["arc"]["levels"]["5"].__setitem__("cooldown", 1),
        "a wait": lambda g, b: b["stim"]["levels"]["5"].__setitem__("cooldown", 99.0),
        "a vanilla wait": lambda g, b: b["v_shovel"]["levels"]["5"].__setitem__("cooldown", 0.99),
        "uses": lambda g, b: b["stim"]["levels"]["5"].__setitem__("duration", "0 uses"),
        "amount per purchase": lambda g, b: b["stim"]["levels"]["5"].__setitem__("yield", 99),
        "a price": lambda g, b: b["plating"].__setitem__("price", 1),
        "a price at a level": lambda g, b: b["plating"]["levels"]["5"].__setitem__("price", 1),
        "a missing path": lambda g, b: b["stim"].__setitem__("tracks", ["effect"]),
        "missing gear": lambda g, b: g["gear"].remove(b["arc"]),
        "an accepted item that doesn't work": lambda g, b: g["accepts"][item_of(g, "arc")]["names"].remove("arc"),
        "an extra accepted item": lambda g, b: g["accepts"]["Shovel"]["names"].append("arc"),
        "an item's value": lambda g, b: g["details"]["Broken robot"].__setitem__("maxValue", 1),
        "an item's weight": lambda g, b: g["details"]["Broken robot"].__setitem__("weight", 3.0),
        "a scrap chance": lambda g, b: next(m for m in g["moons"] if m["scene"] == moons["moons"][0]["scene"])["scrap"][0].__setitem__("rarity", 9999),
        "a missing moon": lambda g, b: g["moons"].remove(next(m for m in g["moons"] if m["scene"] == moons["moons"][0]["scene"])),
        "the amount multiplier": lambda g, b: g.__setitem__("amount_multiplier", 7),
    }
    missed = []
    for name, change in tests.items():
        try: ok = caught(change)
        except Exception as e: ok = False; name += f" ({type(e).__name__}: {e})"
        if not ok: missed.append(name)
    print(f"wiki_game_check.py's own tests: {len(tests) - len(missed)} of {len(tests)} passed", "" if not missed else f"MISSED: {missed}")
    return not missed


def main():
    sys.stdout.reconfigure(encoding="utf-8")
    items, moons = load(os.path.join(HERE, "wiki_items.json"))["items"], load(os.path.join(HERE, "wiki_moons.json"))
    game = load(os.path.join(sys.argv[1], "game.json"))
    print(f"game v{game['net_version']}, Company R&D {game['version']}")
    ok = selftest(items, moons, game)
    bad, n = compare(items, moons, game)
    print("compared:", ", ".join(f"{v} {k}" for k, v in n.items()))
    for b in bad: print("DIFFERENT", b)
    print(f"{len(bad)} differences")
    sys.exit(0 if ok and not bad else 1)


if __name__ == "__main__":
    main()
