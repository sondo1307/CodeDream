import random,json
random.seed(72);T=[]
def t(qs):T.append('%d\n%s\n'%(len(qs),'\n'.join(qs)))
t(['3']);t(['2','3']);t(['1 0','3']);t(['1 -5','2','2','3','1 7','3'])
t(['1 1000000000','1 -1000000000','3','2','3','2','3'])
for k in range(8):
    q=random.randint(5,40) if k<6 else 30000
    qs=[]
    for _ in range(q):
        r=random.random()
        if r<0.4:qs.append('1 %d'%random.randint(-10**9 if k%2 else 0,10**9 if k>3 else 20))
        elif r<0.65:qs.append('2')
        else:qs.append('3')
    t(qs)
qs=['1 %d'%i for i in range(25000)]+['3','2']*12500;t(qs)
qs=['3']*20000+['2']*20000+['1 9','3'];t(qs)
print(json.dumps(T))
