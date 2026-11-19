import sys
d = sys.stdin.read().split()
W, H = int(d[0]), int(d[1])
print(W // 2, H // 2)
