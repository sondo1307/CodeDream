import sys
n = int(sys.stdin.read().split()[0])
s = 0
for i in range(1, n + 1):
    s += 1 / (i * i * i)
print("%.5f" % s)
