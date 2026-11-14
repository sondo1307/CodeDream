import sys
n = int(sys.stdin.read().split()[0])
print("Mien phi" if n < 6 or n > 60 else "Mua ve")
