import random,json
random.seed(165);T=[]
def t(a): T.append('%d\n%s\n'%(len(a),' '.join(map(str,a))))
t([7]);t([-5]);t([-3,-1,-2]);t([5,5,5]);t([0,0]);t([10**9,-10**9,10**9-1,10**9])
for _ in range(4):
    t([random.randint(-5,8) for _ in range(random.randint(1,20))])
t([random.randint(-10**9,10**9) for _ in range(27000)])
t([random.randint(-100,1000) for _ in range(60000)])
t(list(range(1,50001)))
t([-10**9]*26000)
t([random.randint(1,10**9) for _ in range(27000)])
print(json.dumps(T))
