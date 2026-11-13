import random,json
random.seed(28)
T=['2 1 1\n','2 1 3\n','2 2000000000 2000000000\n','2 1 2000000000\n','5 1 16\n','5 3 17\n','200000 1 2000000000\n','200000 10000 2000000000\n','200000 7 1999999999\n','10 1000000000 2000000000\n','3 2 7\n']
while len(T)<15:
    n=random.randint(2,1000);m=random.randint(1,2*10**9);k=random.randint(1,m if random.random()<0.3 else max(1,m//(n*random.randint(1,1000))))
    T.append('%d %d %d\n'%(n,k,m))
print(json.dumps(T))
