import random,json
random.seed(38);T=[]
def t(a): T.append('%d\n%s\n'%(len(a),' '.join(map(str,a))))
t([0]);t([7]);t([0,0,0,0]);t([10**9]*1000);t([1,2,3]);t([3,0,0,3,0,0]);t([1,1,1,2])
for _ in range(4):
    k=random.randint(2,8); s=random.randint(1,20); a=[]
    for _ in range(k):
        parts=[];r=s
        while r>0:
            x=random.randint(0,r); parts.append(x); r-=x
        a+=parts+[0]*random.randint(0,2)
    random.random()<0.3 and a.append(1)
    t(a)
t([random.randint(0,10**9) for _ in range(1000)])
a=[]
while len(a)<990: a+=[random.choice([1,2,3,0])]
t(a)
a=[1]*1000; t(a)
t([random.choice([0,6,12,4,2])*10**7 for _ in range(1000)])
print(json.dumps(T))
