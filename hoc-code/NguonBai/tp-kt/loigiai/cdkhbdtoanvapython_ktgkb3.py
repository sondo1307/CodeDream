import sys
n = int(sys.stdin.read().split()[0])
if n >= 50:
    giam = 30
elif n >= 20:
    giam = 20
elif n >= 10:
    giam = 10
else:
    giam = 0
print(n * 5000 * (100 - giam) // 100)
