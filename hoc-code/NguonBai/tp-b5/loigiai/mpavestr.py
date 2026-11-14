import sys
s = sys.stdin.read().strip()
print("%.6f" % (sum(ord(c) for c in s) / len(s)))
