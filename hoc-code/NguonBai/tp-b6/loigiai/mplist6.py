import sys
d = sys.stdin.read().split()
n = int(d[0])
a = [int(x) for x in d[1:1 + n]]
tong = 0
dem = 0
for x in a:
    if x >= 0:
        tong += x
        dem += 1
if dem == 0:
    print(-1)
else:
    print('%.2f' % (tong / dem))
