import sys
n = int(sys.stdin.read().split()[0])
r = n % 3
if r == 1:
    print("GREEN")
elif r == 2:
    print("RED")
else:
    print("YELLOW")
