import random,json
random.seed(44);T=[]
def t(g): T.append('%d %d\n'%(len(g),len(g[0]))+''.join(' '.join(map(str,r))+'\n' for r in g))
t([[0]]);t([[3,1],[0,2]]);t([[2,0],[1,3]]);t([[3,1,3,1]]);t([[3],[0]])
def pat(m,n):
    g=[[0]*n for _ in range(m)]
    for i in range(m):
        for j in range(n):
            g[i][j]=[[3,1],[0,2]][i%2][j%2] if random.random()<0.9 else random.randint(0,3)
    return g
def pat2(m,n):
    return [[[[2,0],[1,3]][i%2][j%2] for j in range(n)] for i in range(m)]
t(pat2(4,4));t([[[[3,1],[0,2]][i%2][j%2] for j in range(5)] for i in range(5)])
for _ in range(4):
    m=random.randint(2,12);n=random.randint(2,12); t([[random.randint(0,3) for _ in range(n)] for _ in range(m)])
t(pat(370,370))
t([[random.randint(0,3) for _ in range(140)] for _ in range(1000)])
t([[random.randint(0,3) for _ in range(1000)] for _ in range(140)])
t(pat2(1,1000))
print(json.dumps(T[:15]))
