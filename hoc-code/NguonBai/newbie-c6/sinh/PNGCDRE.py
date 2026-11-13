import sys,random
i=int(sys.argv[1]); random.seed(371000+i)
F=[1,1]
while F[-1]<10**18: F.append(F[-1]+F[-2])
cases=[(1,1),(1,10**18),(10**18,10**18),(10**18,999999999999999999),(F[-2],F[-3]),(7,13),(12,18),(18,12),(10**18,5*10**17),(2**59,2**40*3)]
if i<len(cases): print(*cases[i])
else:
    g=random.randint(1,10**6); print(g*random.randint(1,10**18//g), g*random.randint(1,10**18//g))
