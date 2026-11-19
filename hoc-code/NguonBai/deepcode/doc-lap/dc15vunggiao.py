import sys
ax, ay, aw, ah, bx, by, bw, bh = map(int, sys.stdin.read().split()[:8])
dx = min(ax + aw, bx + bw) - max(ax, bx)
dy = min(ay + ah, by + bh) - max(ay, by)
print(dx * dy if dx > 0 and dy > 0 else 0)
