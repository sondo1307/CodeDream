import random,json
random.seed(180);T=[]
def t(n,k): T.append('%d %d\n'%(n,k))
t(1,2);t(1,10);t(2,2);t(10**9,2);t(10**9,10);t(100,10);t(15,2)
for _ in range(8): t(random.randint(1,10**random.randint(2,9)),random.randint(2,10))
print(json.dumps(T))
