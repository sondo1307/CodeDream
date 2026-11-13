import sys
d=sys.stdin.buffer.read().split();m=int(d[0]);n=int(d[1])
s=[0]*n;v=list(map(int,d[2:2+m*n]))
for i in range(m):
    r=v[i*n:(i+1)*n]
    s=[x+y for x,y in zip(s,r)]
best=max(s);j=max(i for i in range(n) if s[i]==best)
print(best,j+1)
