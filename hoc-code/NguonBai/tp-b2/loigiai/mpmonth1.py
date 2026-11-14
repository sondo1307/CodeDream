import sys
x = int(sys.stdin.read().split()[0])
if x == 2:
    print(28)
elif x == 4 or x == 6 or x == 9 or x == 11:
    print(30)
else:
    print(31)
