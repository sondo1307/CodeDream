import sys
t = sys.stdin.read().split()
W, H, w, h, x, y, sp = map(int, t[:7])
keys = "".join(t[7:])
for k in keys:
    if k == 'L':
        x -= sp
    elif k == 'R':
        x += sp
    elif k == 'U':
        y -= sp
    elif k == 'D':
        y += sp
    else:
        continue
    x = max(0, min(x, W - w))
    y = max(0, min(y, H - h))
print(x, y)
