import sys
n = int(sys.stdin.read().split()[0])
for i in range(1, n + 1):
    so = list(range(1, i + 1)) + list(range(i - 1, 0, -1))
    print(" " * (2 * (n - i)) + " ".join(str(x) for x in so))
