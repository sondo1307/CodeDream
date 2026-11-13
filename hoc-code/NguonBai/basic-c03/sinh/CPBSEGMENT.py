import random,json
random.seed(71);T=[]
def t(p,q,s): T.append('%d %d %d\n'%(len(s),p,q)+''.join('%d %d\n'%x for x in s))
def ok(p,q,s):
    # reject if continuous vs integer-point coverage could differ: forbid gap exactly between consecutive integers
    # (i.e. some segment ending at x and another starting at x+1, with no segment covering [x,x+1])
    ends={r for _,r in s}; starts={l for l,_ in s}
    for x in ends:
        if x+1 in starts and not any(l<=x and r>=x+1 for l,r in s): return False
    return True
def g(p,q,s):
    if ok(p,q,s): t(p,q,s); return True
    return False
t(2,5,[(5,9),(0,2),(1,4),(3,5)])
t(0,5,[(-1,3),(3,6)]);t(0,0,[(0,0)]);t(3,3,[(4,5),(0,2)]);t(0,10,[(0,4),(6,10)]);t(-5,5,[(-10,10)]);t(0,100000,[(i*10,i*10+10) for i in range(10000)][:5000])
t(0,9,[(0,3),(3,6),(2,9),(6,9),(1,8)])
cnt=0
while cnt<5:
    n=random.randint(4,15); p=random.randint(-20,20); q=p+random.randint(0,20)
    s=[]
    for _ in range(n):
        l=random.randint(p-4,q); s.append((l,l+random.randint(1,12)))
    if g(p,q,s): cnt+=1
while True:
    n=5000; p=random.randint(-10**5,0); q=p+10**5
    s=[]
    for _ in range(n):
        l=random.randint(p-1000,q); s.append((l,l+random.randint(0,1500)))
    if g(p,q,s): break
p=-50000;q=50000;s=[]
for _ in range(5000):
    l=random.randint(p-100,q); s.append((l,l+random.randint(20,60)))
s.sort()
t(p,q,[(l,r) for l,r in s])
print(json.dumps(T))
