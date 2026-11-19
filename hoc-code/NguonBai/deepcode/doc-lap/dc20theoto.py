import sys
data = sys.stdin.read().split()
n = int(data[0])
tong = {}
for i in range(n):
    ten, d = data[1 + 2 * i], int(data[2 + 2 * i])
    tong[ten] = tong.get(ten, 0) + d
for ten in sorted(tong):
    print(f"{ten}: {tong[ten]}")
best = min(tong, key=lambda t: (-tong[t], t))
print(f"Dan dau: {best}")
