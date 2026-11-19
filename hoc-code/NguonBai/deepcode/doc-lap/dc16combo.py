s = input().strip()
diem = 0
k = 0
best = 0
for c in s:
    if c == 'H':
        k += 1
        diem += 10 * k
        best = max(best, k)
    elif c == 'M':
        k = 0
print(f"DIEM: {diem}")
print(f"COMBO CAO NHAT: {best}")
