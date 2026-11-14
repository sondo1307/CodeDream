import sys
n = int(sys.stdin.read().split()[0])
for i in range(1, n + 1):
    so = [str(x) for x in range(1, n - i + 2)]
    print(" " * (2 * (i - 1)) + " ".join(so))
