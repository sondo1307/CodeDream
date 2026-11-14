import sys
x = int(sys.stdin.read().split()[0])
if x < 50:
    print(x * 2)
elif x > 70:
    print(0)
else:
    print('OH NO')
