import random,json
random.seed(242);T=[]
def t(L,w): T.append('%d %d\n'%(len(w),L)+''.join('%d\n'%x for x in w))
t(5,[3,2,2,4]);t(1,[1]);t(100,[100]);t(10,[1]*10);t(7,[7,7,7]);t(100,[1]*4000)
for n,L in [(6,10),(12,15),(50,30),(200,100)]: t(L,[random.randint(1,L) for _ in range(n)])
t(100,[random.randint(1,100) for _ in range(4000)])
t(100,[random.randint(1,10) for _ in range(4000)])
t(50,[random.randint(20,30) for _ in range(4000)])
t(3,[random.randint(1,3) for _ in range(4000)])
t(100,[random.randint(1,5) for _ in range(4000)])
print(json.dumps(T))
