import sys
a, k, x, y = map(float, sys.stdin.read().split())
dien_tich = a * (a * k)
print(int(dien_tich / x * y + 1e-6))
