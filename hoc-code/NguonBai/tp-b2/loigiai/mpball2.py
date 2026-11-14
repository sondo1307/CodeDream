import sys
n = int(sys.stdin.read().split()[0])
if n % 4 == 1 or n % 4 == 2:
    print("ORANGE")
else:
    print("GREEN")
