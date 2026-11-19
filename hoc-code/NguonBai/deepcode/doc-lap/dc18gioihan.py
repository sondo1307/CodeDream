import sys
W, w, x = map(int, sys.stdin.read().split()[:3])
print(max(0, min(x, W - w)))
