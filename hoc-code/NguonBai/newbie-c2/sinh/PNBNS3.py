import sys, random, json
random.seed(126)
T = []
for t in ['1 1 1 2 2','2 2 1 1 1','1 1 1 2 3','1000 5 1000 6 1000','1 1 2 2 3','1 2 3 4 5','4 4 4 4 1','7 8 7 8 9','3 1 2 3 3','1000 1000 1000 999 999','2 3 2 3 2','6 6 6 6 5']: T.append(t+'\n')
while len(T)<15: T.append(' '.join(str(random.randint(1,3)) for _ in range(5))+'\n')
print(json.dumps(T))
