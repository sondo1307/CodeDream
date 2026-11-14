import sys

def factorial(n):
    kq = 1
    for i in range(2, n + 1):
        kq *= i
    return kq

n = int(sys.stdin.read().split()[0])
print(factorial(n))
