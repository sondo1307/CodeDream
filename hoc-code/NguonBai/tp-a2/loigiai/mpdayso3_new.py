import sys
n, x, a, b = map(int, sys.stdin.read().split())
doan = n // x
cua = doan - 1 if n % x == 0 else doan   # so lan cua
if cua <= 0:
    print(0)
else:
    print(cua * a + (cua - 1) * b)
