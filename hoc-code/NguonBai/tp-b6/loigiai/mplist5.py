import sys
d = sys.stdin.read().split()
n = int(d[0])
a = [int(x) for x in d[1:1 + n]]
tong = 0
for i in range(1, n + 1):
    if i % 2 == 1:
        tong += a[i - 1]
    else:
        tong -= a[i - 1]
print(tong)
