import sys
d=sys.stdin.buffer.read().split()
n=int(d[0]);a=d[1:1+n]
x=int(d[1+n])
print(sum(1 for v in map(int,a) if v<x)+1)
