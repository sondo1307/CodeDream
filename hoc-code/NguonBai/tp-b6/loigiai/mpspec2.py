import sys
a = list(map(int, sys.stdin.read().split()))
dem = 0
for x in a:
    if x > 0:
        s = sum(int(c) for c in str(x))
        if x % s == 0:
            dem += 1
print(dem)
