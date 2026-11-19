import sys
x, y, w, h = map(int, sys.stdin.read().split()[:4])
print("left = " + str(x) + " right = " + str(x + w))
print("top = " + str(y) + " bottom = " + str(y + h))
print("center = " + str(x + w // 2) + " " + str(y + h // 2))
