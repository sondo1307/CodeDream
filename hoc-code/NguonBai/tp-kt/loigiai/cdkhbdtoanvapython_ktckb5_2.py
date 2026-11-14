import sys
d = sys.stdin.read().split()
n = int(d[0])
a = [d[1 + i * n:1 + (i + 1) * n] for i in range(n)]
kq = []
tren, duoi, trai, phai = 0, n - 1, 0, n - 1
while tren <= duoi and trai <= phai:
    for j in range(trai, phai + 1):
        kq.append(a[tren][j])
    tren += 1
    for i in range(tren, duoi + 1):
        kq.append(a[i][phai])
    phai -= 1
    if tren <= duoi:
        for j in range(phai, trai - 1, -1):
            kq.append(a[duoi][j])
        duoi -= 1
    if trai <= phai:
        for i in range(duoi, tren - 1, -1):
            kq.append(a[i][trai])
        trai += 1
print(" ".join(kq))
