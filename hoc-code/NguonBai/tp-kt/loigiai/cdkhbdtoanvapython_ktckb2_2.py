import sys
d = sys.stdin.read().split()
n = int(d[0]); t = int(d[1])
if n <= 0 or n > 120:
    print(0)
elif n < 16:
    print(1)
elif t == 0:
    print(2)
else:
    print(3)
