import sys
d = list(map(int, sys.stdin.read().split()))
cx, cy, r, n = d[0], d[1], d[2], d[3]
out = []
k = 0
for i in range(n):
    x, y = d[4 + 2 * i], d[5 + 2 * i]
    if (x - cx) ** 2 + (y - cy) ** 2 <= r * r:
        out.append("Trung")
        k += 1
    else:
        out.append("Truot")
out.append("Tong so cu trung: %d" % k)
print("\n".join(out))
