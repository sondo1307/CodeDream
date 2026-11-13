import sys,random
i=int(sys.argv[1]);random.seed(211000+i);R=random.randint

# kinds: dense random grids so that paths usually exist; some with no path
cases=[(1,2,0.0),(2,1,0.0),(2,2,0.0),(3,3,0.3),(350,400,0.15),(350,400,0.0),(10,10,0.3),(20,30,0.25),(50,50,0.2),(100,100,0.1),(5,5,0.5),(500,1,0.0),(1,500,0.0),(200,200,0.15),(300,300,0.05)]
M,N,pz=cases[i]
g=[[0 if random.random()<pz else 1 for _ in range(N)] for _ in range(M)]  # g[0] bottom
g[0][0]=1
ti,tj=M-1,N-1
if i in (6,8,13): ti,tj=R(0,M-1),R(0,N-1)
if (ti,tj)==(0,0): ti,tj=M-1,N-1
g[ti][tj]=1
if i==10: g[0][0]=0
if i==3: g[0][1]=g[1][0]=g[1][1]=0
print(M,N);print(ti,tj)
print('\n'.join(' '.join(map(str,r)) for r in g[::-1]))
