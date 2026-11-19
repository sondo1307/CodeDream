import sys
n, k, T = map(int, sys.stdin.read().split()[:3])
print(" ".join(str((i // k) % n) for i in range(T)))
