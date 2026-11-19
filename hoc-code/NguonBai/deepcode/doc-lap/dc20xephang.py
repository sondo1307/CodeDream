import sys
data = sys.stdin.read().split()
n = int(data[0])
ds = [(data[1 + 2 * i], int(data[2 + 2 * i])) for i in range(n)]
ds.sort(key=lambda t: (-t[1], t[0]))
for h, (ten, d) in enumerate(ds, 1):
    print(f"{h}. {ten} {d}")
