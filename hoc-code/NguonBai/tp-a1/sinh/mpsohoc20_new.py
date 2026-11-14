import random, sys
i = int(sys.argv[1]); random.seed(i)
fixed = [(0,-1),(0,-100),(100,-1),(100,-100),(1,-2),(50,-50),(37,-1),(0,-99),(99,-100),(64,-20)]
if i < len(fixed): v = fixed[i]
else: v = (random.randint(0,100), random.randint(-100,-1))
for x in v: print(x)
