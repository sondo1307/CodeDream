import random,json
random.seed(161);T=[]
def q(qs): return '%d\n'%len(qs)+''.join('%d\n%s\n'%(len(a),' '.join(map(str,a))) for a in qs)
T.append(q([[5]]));T.append(q([[3,3]]));T.append(q([[1,2]]));T.append(q([[1]*7,[1]*8]))
T.append(q([[10000]*5,[1,10000,1]]))
for _ in range(5):
    T.append(q([[random.randint(1,random.choice([3,10])) for _ in range(random.randint(1,15))] for _ in range(random.randint(1,8))]))
T.append(q([[random.randint(1,3) for _ in range(140000)]]))
T.append(q([[1]*140000]))
T.append(q([[random.randint(1,100) for _ in range(random.randint(1,5))] for _ in range(10000)]))
T.append(q([[random.randint(1,10000) for _ in range(55001)]]))
T.append(q([[random.randint(1,2) for _ in range(100)] for _ in range(1400)]))
print(json.dumps(T))
