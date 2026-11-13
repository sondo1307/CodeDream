import sys, random, json
random.seed(105)
T = []
M=10**9
for t in [(1,1,1),(M,M,M),(M,M,1),(1,M,M),(M,1,M),(2,2,3),(3,2,2),(2,3,2),(M,M-1,M-2),(3,4,5),(5,3,4)]: T.append('%d %d %d\n'%t)
while len(T)<15:
    a,b,c=sorted(random.randint(1,M) for _ in range(3))
    if a+b>c: T.append('%d %d %d\n'%(c,a,b))
print(json.dumps(T))
