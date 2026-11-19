import json, random
random.seed(1806)
PUB = {"3\n100 50 40 40\n100 200 40 40\n300 100 50 30\n4\n120 120 320 10\n"}
def s(qs, cs):
    return f"{len(qs)}\n" + "".join(f"{x} {y} {w} {h}\n" for x, y, w, h in qs) + f"{len(cs)}\n" + " ".join(map(str, cs)) + "\n"
out = [
    s([(0, 0, 1, 1)], [0]),                                   # trung
    s([(0, 0, 1, 1)], [1]),                                   # mep phai -> truot
    s([(5, 0, 10, 10)], [4, 5, 14, 15]),                      # bien x va x+w
    s([(0, 0, 200, 200)], [100, 100, 100]),                  # trung roi truot
    s([(10, 10, 20, 20), (15, 0, 10, 30), (0, 20, 50, 10)], [20, 20, 20, 20]),  # cung mep duoi 30 -> stt nho
    s([(0, 100, 50, 50), (0, 0, 50, 50), (0, 300, 50, 50)], [25, 25, 25, 25]),  # thu tu theo mep duoi
    s([(1000, 1000, 200, 200)], [1199, 1200, 999, 1000]),     # bien lon
    s([(0, 0, 5, 5), (100, 0, 5, 5)], [50, 60, 1200]),        # tat ca truot, Diem: 0
    s([(10, 10, 30, 30), (10, 10, 30, 30)], [20, 20, 20]),     # trung nhau hoan toan
    s([(0, 500, 100, 1), (0, 300, 100, 200)], [0, 0]),         # mep duoi 501 vs 500
]
# lon
qs = [(random.randint(0, 1000), random.randint(0, 1000), random.randint(1, 200), random.randint(1, 200)) for _ in range(100)]
out.append(s(qs, [random.randint(0, 1200) for _ in range(100)]))
qs = [(random.randint(0, 100), random.choice([0, 100, 200]), random.randint(1, 200), random.choice([50, 100])) for _ in range(100)]
out.append(s(qs, [random.randint(0, 300) for _ in range(100)]))
qs = [(random.randint(0, 50), random.randint(0, 1000), random.randint(100, 200), random.randint(1, 200)) for _ in range(100)]
out.append(s(qs, [random.randint(50, 100) for _ in range(100)]))     # ban het quai
while len(out) < 18:
    n = random.randint(1, 15); m = random.randint(1, 15)
    qs = [(random.randint(0, 300), random.randint(0, 300), random.randint(1, 100), random.randint(1, 100)) for _ in range(n)]
    x = s(qs, [random.randint(0, 400) for _ in range(m)])
    if x not in out and x not in PUB:
        out.append(x)
print(json.dumps(out))
