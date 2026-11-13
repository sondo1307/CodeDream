import sys, random, json
random.seed(7)
T = []
M=10**9
for p in [(0,0),(M,-M),(-M,M),(M,M),(-M,-M),(-1,0),(0,-1),(5,5),(-7,-3),(-3,-7)]: T.append('%d %d\n'%p)
while len(T)<15:
    a=random.randint(-M,M); b=random.choice([a,a+1,a-1,random.randint(-M,M)]); b=max(-M,min(M,b)); T.append('%d %d\n'%(a,b))
print(json.dumps(T))
