import sys, random, json
random.seed(28)
T = []
M=10**9
for p in [(M,M),(-M,-M),(M,-M),(-M,M),(-1,-1),(1,1),(-1,1),(1,-1)]: T.append('%d %d\n'%p)
while len(T)<15:
    a=random.randint(1,M)*random.choice([1,-1]); b=random.randint(1,M)*random.choice([1,-1]); T.append('%d %d\n'%(a,b))
print(json.dumps(T))
