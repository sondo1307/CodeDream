import sys
d = sys.stdin.read().split()
x, y, w, h, px, py = map(int, d[:6])
print("TRUNG" if x <= px <= x + w and y <= py <= y + h else "TRUOT")
