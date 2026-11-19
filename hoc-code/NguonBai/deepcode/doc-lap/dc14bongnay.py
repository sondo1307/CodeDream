import sys
d = list(map(int, sys.stdin.read().split()))
W, H, r, x, y, dx, dy, n = d[:8]
b = 0
for _ in range(n):
    x += dx
    y += dy
    if x - r < 0:
        x = r; dx = -dx; b += 1
    elif x + r > W:
        x = W - r; dx = -dx; b += 1
    if y - r < 0:
        y = r; dy = -dy; b += 1
    elif y + r > H:
        y = H - r; dy = -dy; b += 1
print(x, y)
print("So lan nay:", b)
