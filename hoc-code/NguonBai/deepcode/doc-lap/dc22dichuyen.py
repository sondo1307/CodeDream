W, P, x, v = map(int, input().split())
keys = input().strip()
for k in keys:
    if k == 'L':
        x = max(0, x - v)
    elif k == 'R':
        x = min(W - P, x + v)
print(x)
