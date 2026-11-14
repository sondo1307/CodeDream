import sys
a = list(map(int, sys.stdin.read().split()))
kq = []
for x in a:
    if x < 0:
        kq.append(-1)
    elif x > 0:
        kq.append(1)
    else:
        kq.append(0)
print(' '.join(map(str, kq)))
