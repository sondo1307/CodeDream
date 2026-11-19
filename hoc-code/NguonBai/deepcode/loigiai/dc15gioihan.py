W, w, x, s = map(int, input().split())
moves = input()
for key in moves:
    if key == "L":
        x -= s
    else:
        x += s
    x = max(0, x)
    x = min(W - w, x)
print(x)
