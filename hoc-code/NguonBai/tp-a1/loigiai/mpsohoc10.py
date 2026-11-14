import sys
v = list(map(int, sys.stdin.read().split()))
n, k, d = v[0], v[1], v[2]
vit = n * d
print(vit // k)
print(vit)
