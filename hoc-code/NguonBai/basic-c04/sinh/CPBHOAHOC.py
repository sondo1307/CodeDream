import random,json
random.seed(76);T=[]
W={'C':12,'H':1,'O':16}
def gen(d,n):
    s='';m=0
    for _ in range(n):
        if d>0 and random.random()<0.3:
            a,b=gen(d-1,random.randint(1,3));k=random.randint(2,9) if random.random()<0.7 else 1
            s+='('+a+')'+(str(k) if k>1 else '');m+=b*k
        else:
            e=random.choice('CHO');k=random.randint(2,9) if random.random()<0.5 else 1
            s+=e+(str(k) if k>1 else '');m+=W[e]*k
    return s,m
for s in ['H','C','O','O2','(OH)3','CH4','C2H5OH','((H)2)9','(((C9)9)9)9']:T.append(s+'\n')
while len(T)<13:
    s,m=gen(3,random.randint(2,8))
    if m<=10**6:T.append(s+'\n')
while len(T)<15:
    s,m=gen(4,random.randint(20,40))
    if m<=10**6 and len(s)>80:T.append(s+'\n')
print(json.dumps(T))
