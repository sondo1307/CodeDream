import sys
n = abs(int(sys.stdin.read().split()[0]))
tong = n // 100 + n // 10 % 10 + n % 10
print(tong)
