import sys
n = int(sys.stdin.read().split()[0])
print(n % 10**5)
print(n // 10**3)
print(n // 10**3 % 10)
print(n // 10**3 % 10 * 10 + n // 10**2 % 10)
