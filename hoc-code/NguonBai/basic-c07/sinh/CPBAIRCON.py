import random,json
random.seed(157);T=[]
def t(a,ms): T.append('%d\n%s\n%d\n%s\n'%(len(a),' '.join(map(str,a)),len(ms),'\n'.join('%d %d'%p for p in ms)))
t([1],[(1,1)]);t([1000],[(1000,1000)]);t([5,5,5],[(5,10),(6,3),(1000,7)]);t([1,1000],[(1000,1),(1,1000)]);t([3,2,1],[(3,9),(2,5),(1,1)])
for _ in range(6):
    n=random.randint(1,20);a=[random.randint(1,50) for _ in range(n)]
    ms=[(random.randint(1,60),random.randint(1,100)) for _ in range(random.randint(1,15))]+[(max(a)+random.randint(0,5),random.randint(1,100))]
    random.shuffle(ms);t(a,ms)
a=[random.randint(1,1000) for _ in range(25000)];ms=[(random.randint(1,1000),random.randint(1,1000)) for _ in range(20000)]+[(1000,1000)];random.shuffle(ms);t(a,ms)
t([1000]*30000,[(1000,1000)]*12000)
a=[random.randint(1,1000) for _ in range(50000)];ms=[(random.randint(1,1000),random.randint(1,1000)) for _ in range(10)]+[(1000,999)];t(a,ms)
t([random.randint(1,10) for _ in range(100)],[(b,1000-b) for b in range(1,1000)])
print(json.dumps(T))
