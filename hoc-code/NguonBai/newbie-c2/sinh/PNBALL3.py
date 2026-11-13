import sys, random, json
random.seed(91)
T = []
for v in [1,2,3,4,5,6,10,10**9,10**9-1,10**9-2,10**9-3,10**9-4]: T.append('%d\n'%v)
while len(T)<15: T.append('%d\n'%random.randint(1,10**9))
print(json.dumps(T))
