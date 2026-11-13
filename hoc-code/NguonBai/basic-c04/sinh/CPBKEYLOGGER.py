import random,json,string
random.seed(75);T=[]
A=string.ascii_letters+string.digits
def dec(s):
    L=[];R=[]
    for c in s:
        if c=='-':
            if L:L.pop()
        elif c=='<':
            if L:R.append(L.pop())
        elif c=='>':
            if R:L.append(R.pop())
        else:L.append(c)
    return L+R
def add(s):
    if dec(s):T.append(s+'\n')
for s in ['a','Z9','<<<a>>>','a-b','---x','ab<<-c','abc<<<->>>>>d','<->a','A1b2-<<C']:add(s)
while len(T)<13:
    n=random.randint(5,40);add(''.join(random.choice(A) if random.random()<0.6 else random.choice('-<>') for _ in range(n)))
s=''.join(random.choice(A) if random.random()<0.5 else random.choice('-<>') for _ in range(280000));add(s)
s=''.join(random.choice(A) for _ in range(100000))+'<'*80000+''.join(random.choice(A) for _ in range(60000))+'-'*30000+'>'*30000;add(s)
print(json.dumps(T))
