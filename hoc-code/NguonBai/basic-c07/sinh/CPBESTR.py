import random,json
random.seed(166);T=[]
def t(s,k): T.append('%d %d\n%s\n'%(len(s),k,s))
t('a',0);t('b',1);t('ab',0);t('abab',4);t('aaaa',0);t('abba',1)
for _ in range(4):
    n=random.randint(1,20);t(''.join(random.choice('ab') for _ in range(n)),random.randint(0,n))
n=100000;t(''.join(random.choice('ab') for _ in range(n)),1000)
t('ab'*50000,0)
t(''.join(random.choice('ab') for _ in range(n)),0)
t(''.join('a' if random.random()<0.9 else 'b' for _ in range(n)),500)
t('b'*n,n)
print(json.dumps(T))
