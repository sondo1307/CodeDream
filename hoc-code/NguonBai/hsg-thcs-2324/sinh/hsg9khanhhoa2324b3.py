import sys,random
i=int(sys.argv[1]);random.seed(21000+i)
fix=[[1],[5,5,5],[5,5,5,5],[3,8,4,3,8,1,1],[4,9,1,9,3],[1,2,3,4,5],[10**6]*4+[1,1],[7,7,3,3,3,3]]
if i<len(fix): a=fix[i]
else:
    n=[20,50,500,1000,5000,40000,40000][i-len(fix)]
    V=[10,30,1000,10**6,50,10**6,10**6][i-len(fix)]
    a=[random.randint(1,V) for _ in range(n)]
    if i==14: a=random.sample(range(1,10**6+1),n)
print(len(a));print(*a)
