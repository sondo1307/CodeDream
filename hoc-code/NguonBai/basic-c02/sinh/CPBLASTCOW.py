import random,json
random.seed(43);T=[]
names=['Bessie','Elsie','Daisy','Gertie','Annabelle','Maggie','Henrietta']
def t(L): T.append('%d\n'%len(L)+''.join('%s %d\n'%x for x in L))
t([('Bessie',5)])
t([(nm,3) for nm in names])
t([(nm,3) for nm in names[:5]])
t([(nm,i+1) for i,nm in enumerate(names)])
t([(nm,10) for nm in names[:6]]+[('Henrietta',5)])
t([('Bessie',1),('Elsie',1)])
t([(nm,v) for nm,v in zip(names,[1,1,2,2,3,4,5])])
t([(nm,v) for nm,v in zip(names,[5,4,4,6,7,8,9])])
for _ in range(4):
    k=random.randint(5,30); t([(random.choice(names),random.randint(1,5)) for _ in range(k)])
t([(random.choice(names),random.randint(1,10**4)) for _ in range(22000)])
t([(names[i%7],10**4) for i in range(22000)])
L=[(names[i%7],10**4) for i in range(21999)]+[('Daisy',1)]; t(L)
print(json.dumps(T))
