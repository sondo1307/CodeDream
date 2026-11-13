import random,json
from collections import Counter
random.seed(236);T=[]
def ok(a):
    c=Counter(a);s=set(a)
    return not any(2*x in s and c[x]==1 for x in s)
def t(a):
    assert len(a)>=3 and max(a)<=10**9
    T.append('%d\n%s\n'%(len(a),' '.join(map(str,a))))
t([1,2,8,3,5][::-1]);t([1,1,1]);t([5,7,9]);t([1,1,2]);t([10**9,10**9,10**9])
fib=[1,2];
while fib[-1]+fib[-2]<=10**9: fib.append(fib[-1]+fib[-2])
t([1,1]+fib[1:]) # 1,1,2,3,5,...
t([3,4]+[0]*0+[7,11,18,29,47,76,123,199])
def rnd(n,hi): return [random.randint(1,hi) for _ in range(n)]
for n,hi in [(10,20),(30,60),(100,300),(200,1000)]: t(rnd(n,hi))
a=[1,1]+fib[1:];a+= [random.randint(1,10**9)|1 for _ in range(1000-len(a))]
random.shuffle(a);t(a)
t(rnd(1000,3000))
t(rnd(1000,10**9))
t([2,4,6,8,10,12,14,16,18,20,22,24,26,28,30])
print(json.dumps(T))
