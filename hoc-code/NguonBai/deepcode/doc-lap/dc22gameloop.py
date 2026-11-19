W, b, n = map(int, input().split())
falls = {}
for _ in range(n):
    x, t = map(int, input().split())
    falls.setdefault(t, []).append(x)
keys = input().strip()
caught = lost = 0
for k, c in enumerate(keys, 1):
    if c == 'L':
        b = max(2, b - 1)
    elif c == 'R':
        b = min(W - 1, b + 1)
    for x in falls.get(k, []):
        if b - 1 <= x <= b + 1:
            caught += 1
        else:
            lost += 1
print(f"Hung duoc: {caught}")
print(f"Roi mat: {lost}")
