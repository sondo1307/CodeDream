import sys, random, json
random.seed(112)
T = []
for t in ['1 1 1 1 1','1 2 3 4 5','1000 999 998 997 996','1 2 3 4 1','5 1 2 3 5','1 2 3 3 4','1000 1 1000 2 3','7 8 9 10 10','2 2 3 4 5','1 3 5 7 9']: T.append(t+'\n')
while len(T)<15: T.append(' '.join(str(random.randint(1,random.choice([8,1000]))) for _ in range(5))+'\n')
print(json.dumps(T))
