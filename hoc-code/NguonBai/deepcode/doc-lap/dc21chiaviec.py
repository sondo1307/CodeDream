import sys
tok = sys.stdin.read().split()
T, n = int(tok[0]), int(tok[1])
buoi = []
cur, s = [], 0
for i in range(n):
    name, m = tok[2 + 2 * i], int(tok[3 + 2 * i])
    if cur and s + m > T:
        buoi.append((cur, s))
        cur, s = [], 0
    cur.append(name)
    s += m
if cur:
    buoi.append((cur, s))
for j, (c, s) in enumerate(buoi):
    print(f"Buoi {22 + j} ({s} phut): {', '.join(c)}")
