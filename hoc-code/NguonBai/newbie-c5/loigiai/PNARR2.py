import sys
d=sys.stdin.buffer.read().split()
n=int(d[0]);a=d[1:1+n]
print(b' '.join(a[::-1]).decode())
