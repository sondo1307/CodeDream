import random,json
random.seed(163);T=[]
def t(ct,v): T.append('%d %d\n%s%s\n'%(len(ct),len(v),''.join('%d %d\n'%x for x in ct),' '.join(map(str,v))))
t([(1,1)],[1]);t([(10**9,1)],[1,999999999,10**9]);t([(1,10**9)],[10**9]);t([(1,1)]*5,[1,2,3,4,5]);t([(2,3),(1,1),(3,2)],[6,7,8,13])
for _ in range(5):
    ct=[(random.randint(1,4),random.randint(1,4)) for _ in range(random.randint(1,10))];S=sum(c*x for c,x in ct)
    t(ct,sorted(random.sample(range(1,S+1),random.randint(1,S))))
ct=[(random.randint(1,100),random.randint(1,100)) for _ in range(20000)];S=sum(c*x for c,x in ct);t(ct,sorted(random.sample(range(1,S+1),20000)))
ct=[(1,1)]*30000;t(ct,list(range(1,30001)))
ct=[(random.randint(1,10),1000) for _ in range(20000)];S=sum(c*x for c,x in ct);t(ct,sorted(random.sample(range(1,S+1),20000)))
ct=[(1,1)]*29999+[(1,10**9-29999)];t(ct,sorted(random.sample(range(1,10**9+1),15000)))
ct=[(3,7),(1,1)];t(ct,list(range(1,23)))
print(json.dumps(T))
