d = list(map(int, open(0).read().split()))
w, h, x, y = d[0], d[1], d[2], d[3]
print("TRONG" if 0 <= x <= w - 1 and 0 <= y <= h - 1 else "NGOAI")
