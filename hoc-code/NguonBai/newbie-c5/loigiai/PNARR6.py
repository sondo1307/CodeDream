import sys
d=sys.stdin.buffer.read().split()
n=int(d[0]);a=d[1:1+n]
print(b' '.join(a[0::2]).decode())
print(b' '.join(a[1::2]).decode())
