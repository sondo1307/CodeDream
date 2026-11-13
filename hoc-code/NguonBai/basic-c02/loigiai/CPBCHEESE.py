import sys
d=sys.stdin.buffer.read().split()
M=int(d[0]);N=int(d[1])
g=[list(map(int,d[2+i*N:2+(i+1)*N])) for i in range(M)]
air=[[False]*N for _ in range(M)]
def flood(st):
    new=[]
    stack=list(st)
    while stack:
        i,j=stack.pop()
        for x,y in ((i+1,j),(i-1,j),(i,j+1),(i,j-1)):
            if 0<=x<M and 0<=y<N and not air[x][y] and g[x][y]==0:
                air[x][y]=True; stack.append((x,y)); new.append((x,y))
    return new
start=[]
for i in range(M):
    for j in range(N):
        if (i in (0,M-1) or j in (0,N-1)) and g[i][j]==0 and not air[i][j]:
            air[i][j]=True; start.append((i,j))
flood(start)
cand=set((i,j) for i in range(M) for j in range(N) if g[i][j]==1)
t=0
while cand:
    melt=[]
    for (i,j) in cand:
        c=0
        for x,y in ((i+1,j),(i-1,j),(i,j+1),(i,j-1)):
            if 0<=x<M and 0<=y<N and air[x][y]: c+=1
        if c>=2: melt.append((i,j))
    if not melt:
        # should not happen for valid input
        break
    t+=1
    for i,j in melt: g[i][j]=0; air[i][j]=True
    newair=melt+flood(melt)
    cand=set()
    for i,j in newair:
        for x,y in ((i+1,j),(i-1,j),(i,j+1),(i,j-1)):
            if 0<=x<M and 0<=y<N and g[x][y]==1: cand.add((x,y))
print(t)
