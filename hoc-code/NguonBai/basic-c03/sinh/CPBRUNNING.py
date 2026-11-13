import random,json
random.seed(68);T=[]
def t(b): T.append('%d\n'%len(b)+''.join('%d\n'%x for x in b))
t([0,0,0]);t([0,0,5]);t([0,0,4]);t([2*10**6]*3);t([10,9,8,7,6]);t([0,1,2,3,100]);t([3,8,4,10,9])
for _ in range(4):
    n=random.randint(3,15); t([random.randint(0,25) for _ in range(n)])
n=3*10**4; t([random.randint(0,2*10**6) for _ in range(n)])
t([random.randint(10**6,10**6+n) for _ in range(n)])
t(list(range(n)))
t([random.randint(0,2*10**6) if i else 2*10**6 for i in range(n)])
print(json.dumps(T))
