import sys,random
i=int(sys.argv[1]); random.seed(372000+i)
cases=[(1,1),(2,1),(5,5),(100000,1),(100000,100000),(100000,50000),(100000,99999),(10,3),(30,15),(99991,12345)]
if i<len(cases): print(*cases[i])
else:
    n=random.randint(1,10**5); print(n, random.randint(1,n))
