import sys
s = sys.stdin.read().split()[0]
print(sum(1 for c in s if int(c) % 2 == 1))
