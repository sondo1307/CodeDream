import random,json
random.seed(45);T=[]
def t(g): T.append('%d %d\n'%(len(g),len(g[0]))+''.join(' '.join(map(str,r))+'\n' for r in g))
def blank(m,n): return [[0]*n for _ in range(m)]
g=blank(3,3);g[1][1]=1;t(g)
t(blank(3,4))
g=blank(5,5)
for i in range(1,4):
    for j in range(1,4): g[i][j]=1
t(g)
g=blank(7,7)
for i in range(1,6):
    for j in range(1,6): g[i][j]=1
g[3][3]=0;t(g)  # hole
g=blank(9,9)
for i in range(1,8):
    for j in range(1,8): g[i][j]=1
for i in range(3,6):
    for j in range(3,6): g[i][j]=0
t(g)
for _ in range(5):
    m=random.randint(3,15);n=random.randint(3,15);g=blank(m,n)
    for i in range(1,m-1):
        for j in range(1,n-1): g[i][j]=1 if random.random()<0.7 else 0
    t(g)
g=blank(200,200)
for i in range(1,199):
    for j in range(1,199): g[i][j]=1
t(g)
g=blank(200,200)
for i in range(1,199):
    for j in range(1,199): g[i][j]=1 if random.random()<0.85 else 0
t(g)
# nested rings (holes)
g=blank(200,200)
for i in range(1,199):
    for j in range(1,199):
        d=min(i,j,199-i,199-j)
        g[i][j]=0 if d%6==0 else 1
t(g)
g=blank(4,200)
for j in range(1,199): g[1][j]=g[2][j]=1
t(g)
g=blank(200,3)
for i in range(1,199): g[i][1]=1
t(g)
print(json.dumps(T))
