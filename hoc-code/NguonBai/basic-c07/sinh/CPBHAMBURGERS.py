import random,json
random.seed(176);T=[]
def t(s,n,p,r): T.append('%s\n%d %d %d\n%d %d %d\n%d\n'%(s,*n,*p,r))
t('B',(1,1,1),(1,1,1),1);t('BSC',(1,1,1),(100,100,100),1);t('C'*100,(100,100,100),(100,100,100),10**12)
t('S',(100,1,1),(1,1,1),10**12);t('BBBB',(1,1,1),(100,100,100),1)
for L in [3,5,10,30,60,100,100]:
    s=''.join(random.choice('BSC') for _ in range(L))
    t(s,tuple(random.randint(1,100) for _ in range(3)),tuple(random.randint(1,100) for _ in range(3)),random.randint(1,10**random.randint(1,12)))
t('BSCBS',(100,100,100),(1,1,1),10**12);t('BBSSCC'*16,(1,1,1),(100,100,100),10**12);t('SSSSS',(3,100,100),(7,7,7),20)
print(json.dumps(T))
