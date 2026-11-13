import sys,random
i=int(sys.argv[1]);random.seed(211000+i);R=random.randint

cases=[(1,1),(1,100),(100,100),(100,1),(100,100),(5,10),(10,50),(30,100),(50,20),(100,100),(2,5),(20,100),(100,50),(3,1),(100,100)]
n,M=cases[i]
if i==0: it=[(5,2)]
elif i==4: it=[(100,100)]*n
elif i==14: it=[(R(1,100),R(1,5)) for _ in range(n)]
elif i==13: it=[(1,1),(2,1),(3,1)]
else: it=[(R(1,100),R(1,max(1,min(100,M)))) for _ in range(n)]
print(n,M);print('\n'.join('%d %d'%x for x in it))
