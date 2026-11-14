import sys
a = list(map(int, sys.stdin.read().split()))
mn, mx = min(a), max(a)
vt_min = 0
for i in range(len(a)):
    if a[i] == mn:
        vt_min = i + 1
vt_max = a.index(mx) + 1
print(vt_min, vt_max)
