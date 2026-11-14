import sys
d = sys.stdin.read().split()
n = int(d[0])
a = [int(x) for x in d[1:1 + n]]
tong = 0
for x in a:
    if x % 5 == 1 and x % 6 != 0:
        tong += x
print(tong)
