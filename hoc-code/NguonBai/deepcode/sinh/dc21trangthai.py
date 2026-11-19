import json, random
random.seed(2106)
EV = ["start", "pause", "hit", "resume", "menu", "restart", "quit"]
def test(evs):
    assert 1 <= len(evs) <= 100
    return f"{len(evs)}\n" + " ".join(evs) + "\n"
out = []
out.append(test(["start"]))
out.append(test(["quit"]))
out.append(test(["hit"]))
out.append(test(["quit", "start", "quit", "menu"]))
out.append(test("start hit restart hit restart hit menu start hit quit".split()))
out.append(test("start pause menu start pause resume pause quit resume".split()))
out.append(test("pause resume hit restart menu start start pause pause resume resume".split()))
out.append(test("start jump hit fire restart quit".split()))
out.append(test("start hit menu menu start pause hit quit quit".split()))
out.append(test(["start", "hit", "restart"] * 33 + ["quit"]))
out.append(test(["start"] + ["hit", "restart"] * 49 + ["quit"]))
out.append(test(["quit"] * 100))
out.append(test(["start", "hit"] + ["menu", "start", "hit"] * 32 + ["menu", "quit"]))
for k in range(6):
    n = random.choice([10, 25, 50, 100, 100, 75])
    pool = EV * 3 if k < 4 else EV * 3 + ["jump", "fire"]
    w = [e for e in pool if e != "quit"] if k % 2 == 0 else pool
    evs = [random.choice(w) for _ in range(n)]
    out.append(test(evs))
assert len(set(out)) == len(out)
print(json.dumps(out))
