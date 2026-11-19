def handle_input(b, key, w):
    if key == "L":
        b -= 1
    elif key == "R":
        b += 1
    return max(2, min(b, w - 1))
def check_catch(b, x):
    return b - 1 <= x <= b + 1
w, b, n = map(int, input().split())
apples = []
for i in range(n):
    x, t = map(int, input().split())
    apples.append((x, t))
keys = input().strip()
caught = 0
missed = 0
for k in range(1, len(keys) + 1):
    b = handle_input(b, keys[k - 1], w)
    for x, t in apples:
        if t == k:
            if check_catch(b, x):
                caught += 1
            else:
                missed += 1
print("Hung duoc:", caught)
print("Roi mat:", missed)
