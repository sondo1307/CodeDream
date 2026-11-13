import random,json
random.seed(160);T=[]
def q(qs): return '%d\n'%len(qs)+''.join('%d %d\n%s\n'%(len(a),s,' '.join(map(str,a))) for a,s in qs)
T.append(q([([1],1)]));T.append(q([([0],1)]));T.append(q([([1,1,1],3),([1,1,1],1),([0,0,0],2)]))
T.append(q([([1]*10,200000)]));T.append(q([([0,1,0,0,1,0],2),([1,0,0,1],1)]))
for _ in range(5):
    qs=[]
    for _ in range(random.randint(1,8)):
        n=random.randint(1,20);p=random.random();a=[int(random.random()<p) for _ in range(n)];qs.append((a,random.randint(1,max(1,sum(a)+1))))
    T.append(q(qs))
T.append(q([([random.randint(0,1) for _ in range(140000)],40000)]))
T.append(q([([1]*140000,140000)]))
T.append(q([([int(random.random()<0.05) for _ in range(20)],1) for _ in range(6000)]))
a=[0]*140000
for i in random.sample(range(140000),30):a[i]=1
T.append(q([(a,10)]))
T.append(q([([int(random.random()<0.3) for _ in range(1000)],random.randint(1,300)) for _ in range(140)]))
print(json.dumps(T))
