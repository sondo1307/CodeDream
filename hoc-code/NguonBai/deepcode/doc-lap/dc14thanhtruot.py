import sys
lines = sys.stdin.read().split("\n")
H, h, y, sp = map(int, lines[0].split()[:4])
log = lines[1].strip() if len(lines) > 1 else ""
cnt = 0
top = H - h
for c in log:
    if c == "W":
        y -= sp
    elif c == "S":
        y += sp
    else:
        pass
    if y < 0:
        y = 0
    if y > top:
        y = top
    if y == 0 or y == top:
        cnt += 1
print("Vi tri cuoi:", y)
print("So khung cham bien:", cnt)
