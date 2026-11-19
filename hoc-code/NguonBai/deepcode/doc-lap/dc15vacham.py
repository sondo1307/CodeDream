import sys
ax, ay, aw, ah, bx, by, bw, bh = map(int, sys.stdin.read().split()[:8])
if ax < bx + bw and bx < ax + aw and ay < by + bh and by < ay + ah:
    print("VA CHAM")
else:
    print("KHONG VA CHAM")
