import sys
n = int(sys.stdin.read().split()[0])
bac = [(50, 1678), (50, 1734), (100, 2014), (100, 2536), (10**9, 2834)]
tong = 0
for sl, gia in bac:
    lay = min(n, sl)
    tong += lay * gia
    n -= lay
    if n == 0:
        break
print(tong)
