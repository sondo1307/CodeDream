import sys
d = sys.stdin.read().split()
N = d[0]; Q = int(d[1])
ds = sorted(set(int(c) for c in N))
if Q > len(ds):
    print(-1)
else:
    x = ds[Q-1]
    print(x, "Yes" if x in (2, 3, 5, 7) else "No")
