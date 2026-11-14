import random, sys
i = int(sys.argv[1]); random.seed(i)
fixed = [(-100,1,1,1,1),(100,100,100,1,1),(-100,100,1,100,100),(0,5,7,7,3),(100,1,1,1,100),(-100,100,100,100,100),(0,1,1,1,1),(50,10,3,8,2)]
if i < len(fixed): v = fixed[i]
else: v = (random.randint(-100,100),)+tuple(random.randint(1,100) for _ in range(4))
for x in v: print(x)
