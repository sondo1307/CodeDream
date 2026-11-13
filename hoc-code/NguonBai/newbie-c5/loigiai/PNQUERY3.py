import sys
d=sys.stdin.buffer.read().split()
n,m=int(d[0]),int(d[1]);a=list(map(int,d[2:2+n]))
o=[];k=2+n
for _ in range(m):
    x,y=int(d[k]),int(d[k+1]);k+=2;s=a[x-1:y];o.append("%d %d"%(min(s),max(s)))
print("\n".join(o))
