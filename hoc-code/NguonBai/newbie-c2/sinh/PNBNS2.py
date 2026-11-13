import sys, random, json
random.seed(119)
T = []
for t in ['1 1 1 1 2','2 1 1 1 1','1 2 1 1 1','1000 1000 7 1000 1000','1 1 1 2 2','3 3 3 4 5','1 1 2 2 3','1 2 3 4 5','5 5 5 1 5','9 9 9 9 1000','1000 999 1000 1000 999','4 4 4 4 3']: T.append(t+'\n')
while len(T)<15: T.append(' '.join(str(random.randint(1,2)) for _ in range(5))+'\n')
print(json.dumps(T))
