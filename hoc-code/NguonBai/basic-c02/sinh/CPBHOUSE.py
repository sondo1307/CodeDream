import random,json
random.seed(33);T=[]
def t(s): T.append('%d\n%s\n'%(len(s),s))
t('D');t('DD');t('DDD');t('DVXT');t('X'*10);t('DVDVDV');t('TTTTTVVVVVV')
for _ in range(5):
    n=random.randint(5,40); t(''.join(random.choice('DVX'if _%2 else 'DVXT') for _ in range(n)))
t(''.join(random.choice('DV') for _ in range(100000)))
t('V'*100000)
t(''.join(random.choice('DVXT') for _ in range(99999)))
print(json.dumps(T))
