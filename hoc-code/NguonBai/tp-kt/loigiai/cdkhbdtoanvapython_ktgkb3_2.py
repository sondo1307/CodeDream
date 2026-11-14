import sys
n = int(sys.stdin.read().split()[0])
tong = 0
gia = 20000
for i in range(n):
    tong = tong + gia
    if gia > 9000:
        gia = gia - 1000
print(tong)
