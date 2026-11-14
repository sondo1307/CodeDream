import sys
n = int(sys.stdin.read().split()[0])
le = [str(i) for i in range(1, n + 1, 2)]
chan = [str(i) for i in range(n - n % 2, 0, -2)]
print(" ".join(le + chan))
