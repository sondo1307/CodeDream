W, H, r = map(int, input().split())
x, y, dx, dy = map(int, input().split())
n = int(input())
bounce = 0
for i in range(n):
    x += dx
    y += dy
    if x - r < 0:
        x = r
        dx = -dx
        bounce += 1
    elif x + r > W:
        x = W - r
        dx = -dx
        bounce += 1
    if y - r < 0:
        y = r
        dy = -dy
        bounce += 1
    elif y + r > H:
        y = H - r
        dy = -dy
        bounce += 1
print(x, y)
print("So lan nay:", bounce)
