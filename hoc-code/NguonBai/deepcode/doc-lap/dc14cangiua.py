import sys
d = sys.stdin.read().split()
W, H, w, h = map(int, d[:4])
x = (W - w) // 2
y = (H - h) // 2
print(x, y)
print(x + w, y + h)
