import random,json
random.seed(201);T=[]
def t(s,m): T.append('%s\n%d\n'%(s,m))
t('5',5);t('5',-5);t('7',3);t('0',1);t('11',2);t('123',0+6);t('999999999',9);t('123456789',45);t('123456789',-45);t('123456789',46)
t('102030405',5);t('111111111',3);t('987654321',-7)
t(''.join(random.choice('0123456789') for _ in range(9)),random.randint(-20,20) or 1)
t(''.join(random.choice('0123456789') for _ in range(8)),random.randint(-20,20) or 2)
print(json.dumps(T))
