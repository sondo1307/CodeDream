def update_player(x, key, speed, max_x):
    if key == "L":
        x -= speed
    elif key == "R":
        x += speed
    return max(0, min(x, max_x))
w, p, x, v = map(int, input().split())
keys = input().strip()
for k in keys:
    x = update_player(x, k, v, w - p)
print(x)
