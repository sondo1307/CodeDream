import sys
n = int(sys.stdin.read().split()[0])
s = 0
for i in range(1, n + 1):
    s += (2 * i - 1) / (2 * i)
print("%.5f" % s)
