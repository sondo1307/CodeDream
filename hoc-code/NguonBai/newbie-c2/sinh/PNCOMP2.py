import sys, random, json
random.seed(14)
T = []
M=10**9
for p in [(0,0),(M,M),(-M,-M),(M,-M),(-5,5),(1,1),(7,8),(-1000000000,999999999)]: T.append('%d %d\n'%p)
while len(T)<15:
    a=random.randint(-M,M); b=random.choice([a,a,random.randint(-M,M)]); T.append('%d %d\n'%(a,b))
print(json.dumps(T))
