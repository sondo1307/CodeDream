import sys
d = sys.stdin.read().split()
n = int(d[0])
ten = []
tien = []
for i in range(n):
    ten.append(d[1 + 2 * i])
    tien.append(int(d[2 + 2 * i]))
tong = sum(tien)
for t, x in zip(ten, tien):
    print(f"{t}: {x * 100 / tong:.1f}%")
