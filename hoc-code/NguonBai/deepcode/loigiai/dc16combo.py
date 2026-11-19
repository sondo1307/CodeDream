s = input()
score = 0
combo = 0
best = 0
for c in s:
    if c == "H":
        combo += 1
        score += 10 * combo
        best = max(best, combo)
    else:
        combo = 0
print("DIEM:", score)
print("COMBO CAO NHAT:", best)
