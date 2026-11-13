import sys
d=sys.stdin.buffer.read().split()
n=int(d[0]);a=d[1:1+n]
x=int(d[1+n]);y=int(d[2+n])
print(sum(1 for v in map(int,a) if x<=v<=y))
