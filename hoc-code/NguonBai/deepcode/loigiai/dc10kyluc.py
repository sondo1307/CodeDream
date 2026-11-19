n = int(input())
with open("luot_choi.txt", "w", encoding="utf-8") as f:
    for i in range(n):
        f.write(input().strip() + "\n")
best = {}
turns = {}
with open("luot_choi.txt", "r", encoding="utf-8") as f:
    for line in f:
        name, score = line.strip().split(",")
        score = int(score)
        if name not in best or score > best[name]:
            best[name] = score
        turns[name] = turns.get(name, 0) + 1
for name in sorted(best):
    print(f"{name}: ky luc {best[name]}, {turns[name]} luot")
