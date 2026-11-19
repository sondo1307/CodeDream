W, H = map(int, input().split())
w, h = map(int, input().split())
x = (W - w) // 2
y = (H - h) // 2
print(x, y)
print(x + w, y + h)
