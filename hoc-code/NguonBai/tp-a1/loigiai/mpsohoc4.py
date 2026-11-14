import sys

a, b, x = map(int, sys.stdin.read().split())
hai = a + b
ba = x * hai  # theo ví dụ: 30 + 35 + 3*35 = 170
print(a + hai + ba)
