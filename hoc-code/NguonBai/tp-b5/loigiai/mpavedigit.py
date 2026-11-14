import sys
s = sys.stdin.read().split()[0]
print("%.2f" % (sum(int(c) for c in s) / len(s)))
