import sys
n, k, a, s = map(int, sys.stdin.read().split())
m = n + 1 - 2 * k
if n == 1:
    d = 0
elif m == 0:
    # so thu k nam chinh giua: de bai khong xac dinh duy nhat d, theo vi du lay d = 2
    d = 2
else:
    d = 2 * (s - n * a) // (n * m)
dau = a - (k - 1) * d
print(d)
print(dau)
print(dau + (n - 1) * d)
