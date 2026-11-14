import sys
a = list(map(int, sys.stdin.read().split()))
s = sum(a)
print(s, "%.2f" % (s / len(a)), min(a), max(a))
