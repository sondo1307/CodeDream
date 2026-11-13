import sys
d=sys.stdin.buffer.read().split();m=int(d[0]);n=int(d[1])
a=sorted(map(int,d[2:2+m*n]))
order=[];t,b,l,r=0,m-1,0,n-1
while t<=b and l<=r:
    for j in range(l,r+1): order.append((t,j))
    for i in range(t+1,b+1): order.append((i,r))
    if t<b:
        for j in range(r-1,l-1,-1): order.append((b,j))
    if l<r:
        for i in range(b-1,t,-1): order.append((i,l))
    t+=1;b-=1;l+=1;r-=1
g=[[0]*n for _ in range(m)]
for k,(i,j) in enumerate(order): g[i][j]=a[k]
print('\n'.join(' '.join(map(str,row)) for row in g))
