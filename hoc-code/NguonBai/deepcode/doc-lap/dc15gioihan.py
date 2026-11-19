import sys
data = sys.stdin.read().split()
W, w, x, s = map(int, data[:4])
keys = "".join(data[4:])
for c in keys:
    if c == "L":
        x -= s
    elif c == "R":
        x += s
    if x < 0:
        x = 0
    if x + w > W:
        x = W - w
print(x)
