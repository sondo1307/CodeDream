import sys
n = int(sys.stdin.read().split()[0])
s = 0
for i in range(1, n + 1, 2):
    if n % i == 0:
        s += i
print(s)
