import sys
def spiral(m,n):
    g=[[0]*n for _ in range(m)];order=[]
    t,b,l,r=0,m-1,0,n-1
    while t<=b and l<=r:
        for j in range(l,r+1): order.append((t,j))
        for i in range(t+1,b+1): order.append((i,r))
        if t<b:
            for j in range(r-1,l-1,-1): order.append((b,j))
        if l<r:
            for i in range(b-1,t,-1): order.append((i,l))
        t+=1;b-=1;l+=1;r-=1
    return order
m,n=map(int,sys.stdin.read().split())
g=[[0]*n for _ in range(m)]
for k,(i,j) in enumerate(spiral(m,n)): g[i][j]=k+1
print('\n'.join(' '.join(map(str,row)) for row in g))
