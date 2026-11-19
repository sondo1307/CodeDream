import json, random
random.seed(1904)

TEN = ["An", "Hoc", "Sach", "ChoiGame", "TheThao", "AnVat", "QuaTang", "XeBus",
       "Nuoc", "Khac", "TietKiem", "DoChoi", "Truyen", "Bút".replace("ú", "u")]

# Bỏ bộ có tỉ lệ rơi đúng vào x.x5% (làm tròn nửa mơ hồ).
def ok(vs):
    t = sum(vs)
    return all((2000 * v) % (2 * t) != t for v in vs)

def fmt(items):
    return f"{len(items)}\n" + "".join(f"{n} {v}\n" for n, v in items)

cap = [[("TatCa", 1)], [("Sach", 50000)], [("A", 1), ("B", 1)], [("A", 1), ("B", 2)],
       [("X", 1), ("Y", 1), ("Z", 1)], [("An", 1), ("Hoc", 999999)],
       [("Mot", 7), ("Hai", 7), ("Ba", 7), ("Bon", 7), ("Nam", 7), ("Sau", 7),
        ("Bay", 7), ("Tam", 7), ("Chin", 7), ("Muoi", 7)],
       [("Study", 3), ("Play", 3), ("Sleep", 3)],
       [("AnSang", 15000), ("XeBus", 7000), ("Sach", 45000), ("AnVat", 12000)]]
seen = {"4\nStudy 8\nPlay 6\nExercise 2\nOther 8\n"}
out = []
for it in cap:
    s = fmt(it)
    if ok([v for _, v in it]) and s not in seen:
        seen.add(s); out.append(s)
while len(out) < 18:
    n = random.choice([10, 10, random.randint(2, 10)])
    names = random.sample(TEN, n)
    big = random.random() < 0.5
    vs = [random.randint(1, 100) * (1000 if big else 1) for _ in range(n)]
    if ok(vs):
        s = fmt(list(zip(names, vs)))
        if s not in seen:
            seen.add(s); out.append(s)
print(json.dumps(out))
