import sys
a = int(sys.stdin.read().split()[0])
MOD = 20122007
res = 1
d = 1
while d * d <= a:
    if a % d == 0:
        res = res * (pow(3, d, MOD) - 1) % MOD
        if d != a // d:
            res = res * (pow(3, a // d, MOD) - 1) % MOD
    d += 1
print(res % MOD)
