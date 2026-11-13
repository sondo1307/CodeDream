import random,json
random.seed(171);T=[]
def t(s): T.append('%d\n%s\n'%(len(s),'\n'.join(s)))
def w(L,al): return ''.join(random.choice(al) for _ in range(L))
t(['a']);t(['a','a']);t(['abc','abcd','imaabcnema','axbc']);t(['ab','ba','aba','bab']);t(['zzzzzzzzzz']*5)
for _ in range(5):
    t([w(random.randint(1,5),'ab') for _ in range(random.randint(1,12))])
t([w(random.randint(1,10),'ab') for _ in range(20000)])
t([w(10,'abcdefghijklmnopqrstuvwxyz') for _ in range(20000)])
t(['a']*20000)
t([w(random.randint(1,4),'abc') for _ in range(20000)])
t([w(random.randint(1,10),'abcde') for _ in range(20000)])
print(json.dumps(T))
