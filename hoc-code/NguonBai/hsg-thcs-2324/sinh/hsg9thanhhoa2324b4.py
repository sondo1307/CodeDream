import sys,random
i=int(sys.argv[1]);random.seed(26000+i)
fix=[[(1,2),(1,-2),(0,2)],[(1,2),(1,-2),(1,-4)],[(0,0),(1,0)],[(5,1),(5,2)],[(10**9,-10**9),(-10**9,10**9),(10**9,10**9)]]
if i<len(fix): L=fix[i]
else:
    n=[10,100,1000,1000,5000,15000,15000,15000,13000,15000][i-5]
    A=[3,10,10**5,1,10**5,10,1000,10**5,10**9,1][i-5]
    s=set()
    while len(s)<n:
        s.add((random.randint(-A,A),random.randint(-10**5,10**5) if i<13 else random.randint(-10**9,10**9)))
    L=list(s); random.shuffle(L)
print(len(L));print('\n'.join(f"{a} {b}" for a,b in L))
