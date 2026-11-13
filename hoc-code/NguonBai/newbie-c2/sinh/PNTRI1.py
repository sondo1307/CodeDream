import sys, random, json
random.seed(98)
T = []
M=10**9
for t in [(1,1,1),(1,2,3),(3,1,2),(2,3,1),(1,1,2),(M,M,M),(M,M,1),(1,M,M),(M,1,M),(1,1,M),(500000000,500000000,M),(500000000,500000001,M)]: T.append('%d %d %d\n'%t)
while len(T)<15: T.append('%d %d %d\n'%tuple(random.randint(1,M) for _ in range(3)))
print(json.dumps(T))
