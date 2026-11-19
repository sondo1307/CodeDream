import sys
a = sys.stdin.read().split()
k, d, n = int(a[0]), int(a[1]), int(a[2])
fs = [int(x) for x in a[3:3 + n]]
ket_thuc = [0] * k  # frame khi kênh rảnh trở lại
phat = bo = 0
for f in fs:
    i = min(range(k), key=lambda j: ket_thuc[j])
    if ket_thuc[i] <= f:
        ket_thuc[i] = f + d
        phat += 1
    else:
        bo += 1
print(f"Phat: {phat}")
print(f"Bi bo: {bo}")
