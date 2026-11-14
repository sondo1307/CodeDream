import sys
a = sys.stdin.read().split()
b = a[::-1]
kq = b[1::2] + b[0::2]
print(' '.join(kq))
