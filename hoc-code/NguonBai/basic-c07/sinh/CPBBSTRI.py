import random,json
random.seed(156);T=[]
G=10**9
def t(a): T.append('%d\n%s\n'%(len(a),' '.join(map(str,a))))
t([1,2]);t([1,1,1]);t([1,2,3]);t([2,2,3]);t([5,5,5,5]);t([G,G,G]);t([1,2,4,8,16,32]);t([4,3,1,5,7])
for _ in range(4):
    t([random.randint(1,20) for _ in range(random.randint(3,30))])
t([random.randint(1,G) for _ in range(5000)])
t([random.randint(1,100) for _ in range(5000)])
t([1<<min(i,29) if i<30 else random.randint(1,G) for i in range(3000)])
print(json.dumps(T))
