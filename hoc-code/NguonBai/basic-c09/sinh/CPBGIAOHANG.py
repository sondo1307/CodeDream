import random,json
random.seed(247);T=[]
def t(Tm,a,b):
    a=sorted(a);b=sorted(b)
    T.append('%d\n%d\n%s\n%d\n%s\n'%(Tm,len(a),' '.join(map(str,a)),len(b),' '.join(map(str,b))))
t(10,[2,2,2,2,2,4,4,4],[3,3,6,6])
t(1,[1],[1]);t(1,[2],[2]);t(1000,[1000],[1000]);t(5,[3,3,3],[6]);t(7,[4,4,3],[5])
t(10,[6,6,6,6],[1,1,1,1,1,1,1,1,1,1,1])
for _ in range(4):
    n=random.randint(3,20);m=random.randint(3,20);Tm=random.randint(10,60)
    t(Tm,[random.randint(1,15) for _ in range(n)],[random.randint(1,15) for _ in range(m)])
t(1000,[random.randint(1,1000) for _ in range(500)],[random.randint(1,1000) for _ in range(500)])
t(1000,[random.randint(1,10) for _ in range(500)],[random.randint(1,20) for _ in range(500)])
t(1000,[random.randint(1,4) for _ in range(500)],[random.randint(1,3) for _ in range(500)])
t(999,[random.choice([3,5,7,11]) for _ in range(500)],[1000]*500)
print(json.dumps(T))
