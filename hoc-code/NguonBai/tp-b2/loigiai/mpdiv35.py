import sys
n = int(sys.stdin.read().split()[0])
print(1 if n % 3 == 0 or n % 5 == 0 else 0)
