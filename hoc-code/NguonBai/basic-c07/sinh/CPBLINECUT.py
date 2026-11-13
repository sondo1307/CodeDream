import random,json
random.seed(174);T=[]
def t(l,k): T.append('%d %d\n%s\n'%(len(l),k,'\n'.join(map(str,l))))
t([1],1);t([1],2);t([10**6],30000);t([5,5,5],3);t([1,1,1],4);t([100,1],2);t([7,8,9],1)
for n in [5,10,50,100,1000]:
    l=[random.randint(1,10**6) for _ in range(n)];t(l,random.randint(1,30000))
t([random.randint(1,10**6) for _ in range(30000)],30000)
t([random.randint(1,100) for _ in range(30000)],30000)
t([10**6]*30000,1)
print(json.dumps(T))
