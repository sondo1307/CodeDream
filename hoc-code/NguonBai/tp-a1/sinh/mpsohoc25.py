import random, sys
i = int(sys.argv[1]); random.seed(i)
# cuu c >= 0, de d > c, 4(c+d) <= 1000
fixed = [(0,1),(0,250),(124,125),(1,2),(45,47),(0,2),(10,240),(1,249)]
if i < len(fixed): c, d = fixed[i]
else:
    while True:
        c = random.randint(0, 124); d = random.randint(c+1, 250)
        if 4*(c+d) <= 1000: break
print(4*(c+d)); print(4*(d-c))
