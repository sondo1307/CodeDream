import random,json
random.seed(154);T=[]
G=10**9
def t(d,x): T.append('%d %d\n%s\n'%(len(x),d,' '.join(map(str,x))))
def inc(n,lo,hi): return sorted(random.sample(range(lo,hi+1),n))
t(5,[1]);t(5,[1,2]);t(1,[1,2,3]);t(2,[1,2,3]);t(G,[-G,0,G]);t(2*G-1,[-G,0,G]);t(3,[1,2,3,4])
for _ in range(4):
    n=random.randint(3,30);t(random.randint(1,20),inc(n,-50,50))
t(G,list(range(1,50001)))
t(random.randint(1,10**8),inc(27000,-G,G))
t(1,inc(27000,-G,G))
t(1000,inc(40000,-10**6,10**6))
print(json.dumps(T))
