import sys
n = int(sys.stdin.read().split()[0])
tong = 0
i = 1
while i * i <= n:
    tong += i * i
    i += 1
print(tong)
