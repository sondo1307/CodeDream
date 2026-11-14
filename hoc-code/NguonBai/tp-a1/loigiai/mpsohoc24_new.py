import sys

# Sau khi chuyen: kho 1 = (n + y) / 2, kho 2 = (n - y) / 2
# Ban dau: kho 1 = (n + y) / 2 - x, kho 2 = n - kho 1
n, x, y = map(int, sys.stdin.read().split())
k1 = (n + y) // 2 - x
print(k1)
print(n - k1)
