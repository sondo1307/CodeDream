import sys
d = sys.stdin.read().split()
k = int(d[0]); i = 1
nut = []
for _ in range(k):
    nut.append((d[i], int(d[i+1]), int(d[i+2]), int(d[i+3]), int(d[i+4]))); i += 5
m = int(d[i]); i += 1
out = []
for _ in range(m):
    px, py = int(d[i]), int(d[i+1]); i += 2
    kq = "KHONG CO"
    for ten, x, y, w, h in nut:
        if x <= px <= x + w and y <= py <= y + h:
            kq = ten
            break
    out.append(kq)
print("\n".join(out))
