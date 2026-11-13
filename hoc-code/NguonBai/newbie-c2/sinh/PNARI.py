import sys, random, json
random.seed(70)
T = []
for t in ['1 1 1','1000000000 1000000000 1000000000','1 2 4','1 1000 1000000','1 500000000 999999999','999999999 500000000 2','1000000000 100000000 10000000','1 2 5','7 7 8','8 4 2','2 4 8','5 10 20']: T.append(t+'\n')
while len(T)<15:
    a=random.randint(1,10**6); d=random.randint(1,10**6); T.append('%d %d %d\n'%(a,a+d,a+2*d+random.choice([0,1])))
print(json.dumps(T))
