import sys
d=sys.stdin.buffer.read().split()
n=int(d[0]);a=d[1:1+n]
a=sorted(map(int,a))
print(a[1],a[-2])
