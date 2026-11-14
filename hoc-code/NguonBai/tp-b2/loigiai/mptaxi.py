import sys
n = int(sys.stdin.read().split()[0])
if n == 1:
    t = 10000
elif n <= 5:
    t = 10000 + 8000 * (n - 1)
else:
    t = 10000 + 8000 * 4 + 6000 * (n - 5)
print(t)
