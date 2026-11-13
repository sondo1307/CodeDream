import sys
d=sys.stdin.buffer.read().split()
m,n,q=int(d[0]),int(d[1]),int(d[2]);k=3
g=[]
for i in range(m):g.append(list(map(int,d[k:k+n])));k+=n
o=[]
for _ in range(q):
    t=int(d[k])
    x,y,u,v=int(d[k+1])-1,int(d[k+2])-1,int(d[k+3]),int(d[k+4])
    if t==1:
        z=int(d[k+5]);k+=6
        for i in range(x,u):
            r=g[i]
            for j in range(y,v):r[j]+=z
    else:
        k+=5;o.append(str(max(max(g[i][y:v]) for i in range(x,u))))
print("\n".join(o))
