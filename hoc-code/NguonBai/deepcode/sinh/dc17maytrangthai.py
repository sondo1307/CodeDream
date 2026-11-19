import json, random
random.seed(1703)
EV = ["START", "BOARD", "PAUSE", "DIE", "RESUME", "MENU", "AGAIN", "BACK"]
tests = []
def add(evs):
    assert 1 <= len(evs) <= 100
    s = f"{len(evs)}\n" + "".join(e + "\n" for e in evs)
    if s not in tests and s != "6\nPAUSE\nSTART\nPAUSE\nRESUME\nDIE\nAGAIN\n":
        tests.append(s)
add(["START"])
add(["BACK"])
add(["MENU"])
add(["BOARD", "BACK"])
add(["BOARD", "START", "BACK", "START"])
add(["START", "START", "PAUSE", "PAUSE", "RESUME", "RESUME"])
add(["START", "PAUSE", "MENU", "BOARD", "BACK", "START", "DIE", "MENU"])
add(["START", "DIE", "AGAIN", "DIE", "AGAIN", "PAUSE", "DIE", "RESUME", "DIE"])
add(["START", "DIE", "RESUME", "PAUSE", "BACK", "MENU", "AGAIN", "START"])
add(["JUMP", "START", "FIRE", "PAUSE", "QUIT", "RESUME"])
add(EV)
add(["PAUSE"] * 100)
add(["START", "PAUSE", "RESUME"] * 33 + ["DIE"])
while len(tests) < 18:
    n = random.choice([random.randint(5, 20), 100])
    add([random.choice(EV) for _ in range(n)])
print(json.dumps(tests))
