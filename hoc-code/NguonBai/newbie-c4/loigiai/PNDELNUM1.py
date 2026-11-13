import sys
s=sys.stdin.readline().strip()
print(''.join(c for c in s if not c.isdigit()))
