import sys
t = sys.stdin.read().split()
n = int(t[0])
ds = [(t[1 + 2 * i], int(t[2 + 2 * i])) for i in range(n)]
ds.sort(key=lambda p: (-p[1], p[0]))
for i, (ten, d) in enumerate(ds[:3], 1):
    print(f"{i}. {ten} - {d}")
