W, w, x = map(int, input().split())
if x < 0:
    x = 0
if x > W - w:
    x = W - w
print(x)
