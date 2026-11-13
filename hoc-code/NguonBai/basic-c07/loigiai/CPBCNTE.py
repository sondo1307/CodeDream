import sys
d=sys.stdin.buffer.read().split();m=int(d[0]);A=set(map(int,d[1:1+m]));n=int(d[1+m])
print(sum(1 for v in map(int,d[2+m:2+m+n]) if v in A))
