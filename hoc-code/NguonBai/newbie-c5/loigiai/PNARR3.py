import sys
d=sys.stdin.buffer.read().split()
n=int(d[0]);a=d[1:1+n]
k=int(d[1+n])
print(b' '.join(a[k-1::-1]+a[:k-1:-1]).decode())
