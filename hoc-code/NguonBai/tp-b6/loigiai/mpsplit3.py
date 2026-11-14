import sys
a = sys.stdin.read().split()
print(' '.join(a[0::2]))
print(' '.join(a[1::2]))
