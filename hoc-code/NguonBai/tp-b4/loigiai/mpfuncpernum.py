import sys

def perfectNumer(n):
    if n < 2:
        return False
    tong = 1
    i = 2
    while i * i <= n:
        if n % i == 0:
            tong += i
            if i != n // i:
                tong += n // i
        i += 1
    return tong == n

n = int(sys.stdin.read().split()[0])
if perfectNumer(n):
    print("is perfect number")
else:
    print("is not perfect number")
