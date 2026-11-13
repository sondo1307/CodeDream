import sys
d=sys.stdin.buffer.read().split()
n,m=int(d[0]),int(d[1]);p=[0]
for v in d[2:2+n]:p.append(p[-1]+int(v))
o=[];k=2+n
for _ in range(m):
    x,y=int(d[k]),int(d[k+1]);k+=2;o.append(str(p[y]-p[x-1]))
print("\n".join(o))
