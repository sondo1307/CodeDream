import sys
n, x = map(int, sys.stdin.read().split()[:2])
so_hop = (n + x - 1) // x
du = n % x
print(so_hop, du)
