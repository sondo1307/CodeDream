import random,json,string
random.seed(81);T=[]
def w(a,b):return ''.join(random.choice(string.ascii_lowercase) for _ in range(random.randint(a,b)))
def t(d,q):T.append('%d\n%s\n%d\n%s\n'%(len(d),'\n'.join('%s %s'%p for p in d),len(q),'\n'.join(q)))
def mk(n,m,a,b,pf):
    tc=set()
    while len(tc)<n:tc.add(w(a,b))
    tc=list(tc);d=[(w(a,b),x) for x in tc]
    q=[random.choice(tc) if random.random()<pf else w(a,b) for _ in range(m)]
    t(d,q)
t([('a','b')],['b']);t([('a','b')],['a']);t([('xin','x'),('chao','ch')],['ch','x','ch','xin'])
t([('khong','hok'),('khong','ko'),('em','e')],['ko','hok','e','em'])
for k in range(8):mk(random.randint(1,30),random.randint(1,30),1,4,0.6)
mk(8000,8000,1,20,0.5)
mk(4500,4500,18,20,0.9)
mk(500,90000,1,2,0.5)
print(json.dumps(T))
