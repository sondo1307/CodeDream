import sys
d=sys.stdin.buffer.read().split();n,m=int(d[0]),int(d[1])
a=sorted(map(int,d[2:2+n]),reverse=True);v=sorted(map(int,d[2+n:2+n+m]))[:n]
print(sum(x*y for x,y in zip(a,v)))
