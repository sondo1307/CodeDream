import random,json
random.seed(167);T=[]
def t(m,k,a): T.append('%d %d %d\n%s\n'%(len(a),m,k,' '.join(map(str,a))))
t(1,1,[1]);t(1,1,[1,1,1]);t(5,3,[2,2,2,2,2]);t(3,1,[-3,3,0,-3]);t(2,10,[1,-1,2])
for _ in range(5):
    m=random.randint(1,5);t(m,random.randint(1,3),[random.randint(-m,m) for _ in range(random.randint(1,20))])
t(100000,1,[random.randint(-100000,100000) for _ in range(38000)])
t(10,50,[random.randint(-10,10) for _ in range(75000)])
t(100000,100000,[random.randint(-100000,100000) for _ in range(38000)])
t(1,1,[random.choice([-1,1,0]) for _ in range(100000)])
t(100000,2,[i%1000 for i in range(75000)])
print(json.dumps(T))
