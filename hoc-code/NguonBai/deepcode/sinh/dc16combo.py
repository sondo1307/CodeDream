import json, random
random.seed(1605)
cases = ["H", "M", "HH", "MM", "HM", "MH", "M" * 1000, "H" * 1000, "HM" * 500,
         "MHHHHHMHH", "HHHMHHH", "H" * 999 + "M", "M" * 999 + "H", "HHMMMHHHHM"]
while len(cases) < 19:
    n = random.choice([15, 100, 1000])
    p = random.choice([0.5, 0.8, 0.95])
    s = "".join("H" if random.random() < p else "M" for _ in range(n))
    if s not in cases and s != "HHMHHHM":
        cases.append(s)
print(json.dumps([s + "\n" for s in cases]))
