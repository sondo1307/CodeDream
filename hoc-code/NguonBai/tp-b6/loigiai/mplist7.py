import sys
d = sys.stdin.read().split()
n = int(d[0])
k = int(d[1])
a = [int(x) for x in d[2:2 + n]]
tong = 0
dem = 0
for x in a:
    if x % k == 0:
        tong += x
        dem += 1
if dem == 0:
    print(-1)
else:
    print('%.2f' % (tong / dem))
