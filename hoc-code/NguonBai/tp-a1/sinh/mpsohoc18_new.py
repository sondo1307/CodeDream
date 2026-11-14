import random, sys
i = int(sys.argv[1]); random.seed(i)
fixed = [(-100,1,1,100),(100,100,100,1),(-100,1,1,1),(0,1,1,1),(100,1,1,100),(-100,100,100,100),(0,10,10,100),(-50,2,25,1),(7,3,3,9)]
if i < len(fixed): v = fixed[i]
else: v = (random.randint(-100,100), random.randint(1,100), random.randint(1,100), random.randint(1,100))
for x in v: print(x)
