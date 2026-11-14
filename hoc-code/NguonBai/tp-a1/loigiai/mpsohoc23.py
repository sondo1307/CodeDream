import sys

k, a, b = map(int, sys.stdin.read().split())
tong = a - 2 * k
green = (tong + b) // 2
pink = green - b
print(green)
print(pink)
