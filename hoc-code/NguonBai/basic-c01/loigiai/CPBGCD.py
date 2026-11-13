import sys
n = int(sys.stdin.read().split()[0])
d = 2; sp = n
while d * d <= n:
    if n % d == 0: sp = d; break
    d += 1
print(n // sp)
