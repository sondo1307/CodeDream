import json, random
random.seed(1603)
seqs = [
    ["+"], ["-"],
    ["+"] * 5, ["-"] * 5,
    ["+"] * 100, ["-"] * 100,
    ["+"] * 8 + ["-"] * 3,          # cham tran roi giam
    ["-"] * 9 + ["+"] * 2,          # cham san roi tang
    ["+", "-"] * 50,
    ["+"] * 50 + ["-"] * 50,
    ["-"] * 50 + ["+"] * 50,
    ["+", "+", "-", "+", "-", "-", "-"],
]
while len(seqs) < 18:
    n = random.choice([10, 30, 60, 100])
    s = [random.choice("+-") for _ in range(n)]
    if s not in seqs:
        seqs.append(s)
print(json.dumps([" ".join(s) + "\n" for s in seqs]))
