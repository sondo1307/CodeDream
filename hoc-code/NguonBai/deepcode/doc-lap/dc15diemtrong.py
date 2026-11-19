import sys
x, y, w, h, px, py = map(int, sys.stdin.read().split()[:6])
print("TRUNG" if x <= px < x + w and y <= py < y + h else "TRUOT")
