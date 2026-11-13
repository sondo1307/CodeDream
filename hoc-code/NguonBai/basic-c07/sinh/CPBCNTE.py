import random,json
random.seed(149);T=[]
M=10**9-1
def t(a,b): T.append('%d\n%s\n%d\n%s\n'%(len(a),' '.join(map(str,a)),len(b),' '.join(map(str,b))))
t([1],[1]);t([1],[2]);t([5,5,5],[5,5,5,5]);t([-3,0,3],[0,-3,3,4]);t([M,-M],[M,-M,0]);t([1,2,3],[4,5,6])
for _ in range(7):
    m=random.randint(1,30);n=random.randint(1,30)
    t([random.randint(-15,15) for _ in range(m)],[random.randint(-15,15) for _ in range(n)])
t([random.randint(-M,M) for _ in range(14000)],[random.randint(-M,M) for _ in range(14000)])
a=[random.randint(-10**6,10**6) for _ in range(19000)]
t(a,[random.randint(-10**6,10**6) for _ in range(19000)])
print(json.dumps(T))
