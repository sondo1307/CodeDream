import random,json
random.seed(158);T=[]
def t(s,a): T.append('%d %d\n%s\n'%(len(a),s,' '.join(map(str,a))))
t(1,[1]);t(1,[2]);t(5,[6,7,8]);t(10**9,[10**4]*10);t(3,[1,1,1,1]);t(10,[1,2,3,4,5,6]);t(10,[6,5,4,3,2,1])
for _ in range(4):
    t(random.randint(1,40),[random.randint(1,15) for _ in range(random.randint(1,25))])
t(10**9,[random.randint(1,10**4) for _ in range(50000)])
t(random.randint(10**5,10**7),[random.randint(1,10**4) for _ in range(50000)])
t(50000,[random.randint(1,10**4) for _ in range(50000)])
t(10**4,[10**4]*50000)
print(json.dumps(T))
