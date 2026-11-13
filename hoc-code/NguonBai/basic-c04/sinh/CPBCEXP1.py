import random,json
random.seed(77);T=[]
for s in ['5','7/2','1-2','10/3','2*3/4-5+6','100/7*7','1/3-1/3','9-9*1']:T.append(s+'\n')
while len(T)<13:
    n=random.randint(2,12);s=str(random.randint(1,100))
    for _ in range(n):s+=random.choice('+-*/')+str(random.randint(1,100))
    T.append(s+'\n')
while True:
    s=str(random.randint(1,1000))
    for _ in range(300):s+=random.choice('++--*/')+str(random.randint(1,1000))
    if abs(eval(s))<1e7:break
T.append(s+'\n')
s=str(random.randint(1,9))
for _ in range(2000):s+=random.choice('+-/')+str(random.randint(1,9))
T.append(s+'\n')
print(json.dumps(T))
