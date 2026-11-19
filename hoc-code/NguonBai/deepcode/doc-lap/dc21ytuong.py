import sys
tok = sys.stdin.read().split()
n = int(tok[0])
best = None
i = 1
for _ in range(n):
    name = tok[i]
    d = list(map(int, tok[i + 1:i + 6]))
    i += 6
    if min(d) < 3:
        continue
    s = sum(d)
    if best is None or s > best[1]:
        best = (name, s)
if best:
    print(f"Chon: {best[0]} ({best[1]} diem)")
else:
    print("Khong co y tuong phu hop")
