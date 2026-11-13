import random,json
random.seed(202);T=[]
def t(M,a): T.append('%d %d\n%s\n'%(M,len(a),' '.join(map(str,a))))
t(5,[3]);t(5,[7]);t(5,[100,100]);t(5,[100,1]);t(999999999,[10**9,10**9]);t(7,[1,2,3])
t(100,[2,3,4,5,6]);t(50,[7,3,9,2]);t(1000,[1,1,1,1,1,1,1,1])
for n in (9,9,10):
    a=[random.randint(1,20) for _ in range(n)]; t(random.randint(1,10**6),a)
t(random.randint(10**8,10**9-1),[random.randint(1,10**9) for _ in range(9)])
t(123456789,[random.randint(1,1000) for _ in range(10)])
t(17,[3,7,9,11,13,6,2,8,5,4])
print(json.dumps(T))
