import sys
n, a, b = map(int, sys.stdin.read().split())
# chiều dài + chiều rộng = n/2; rộng = n*a/(2(a+b)), dài = n*b/(2(a+b))
print(n * n * a * b // (4 * (a + b) * (a + b)))
