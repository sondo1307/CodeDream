import random, sys
i = int(sys.argv[1]); random.seed(i)
M = 1000000
fixed = [(0,0,0,0),(M,M,M,M),(M,0,0,M),(100,10,5,1),(100,10,5,2),(100,10,5,3),(0,1,1,0),(M,1,1,M),(30,3,4,6),(1000,7,0,9)]
if i < len(fixed): v = fixed[i]
elif i < 13: v = (random.randint(0,1000), random.randint(0,20), random.randint(0,20), random.randint(0,50))
else: v = tuple(random.randint(0,M) for _ in range(4))
for x in v: print(x)
