import sys
n = int(sys.stdin.read().split()[0])
if n <= 5:
    gia = 100000
elif n <= 10:
    gia = 90000
elif n <= 20:
    gia = 85000
elif n <= 50:
    gia = 80000
elif n <= 100:
    gia = 72000
else:
    gia = 70000
print(n * gia)
