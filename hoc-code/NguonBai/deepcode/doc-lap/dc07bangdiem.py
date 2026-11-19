import sys
a = [int(x) for x in sys.stdin.read().split()]
s = sum(a)
print(s)
print(round(s / len(a), 1))
