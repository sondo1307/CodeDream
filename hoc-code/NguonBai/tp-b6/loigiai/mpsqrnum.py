import sys, math
a = list(map(int, sys.stdin.read().split()))
dem = 0
for x in a:
    if x >= 0 and math.isqrt(x) ** 2 == x:
        dem += 1
print(dem)
