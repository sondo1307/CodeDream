import sys
d = sys.stdin.read().split()
n = int(d[0])
a = [int(x) for x in d[1:1 + n]]
dem = 0
tong = 0
for x in a:
    if x % 2 == 0:
        dem += 1
    else:
        tong += x
print(dem, tong)
