import sys
n = abs(int(sys.stdin.read().split()[0]))
a = n // 100
b = n // 10 % 10
c = n % 10
print(a * b * c)
