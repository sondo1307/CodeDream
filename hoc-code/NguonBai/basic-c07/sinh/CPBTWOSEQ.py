import random,json
random.seed(164);T=[]
def t(a): T.append('%d\n%s\n'%(len(a),' '.join(map(str,a))))
t([1,2]);t([2,1]);t([1,2,1,2,1,2]);t([1]*5+[2]);t([2,2,2,1,1]);t([1,2,2,2,2,1])
for _ in range(4):
    while True:
        a=[random.randint(1,2) for _ in range(random.randint(2,20))]
        if len(set(a))==2:break
    t(a)
t([1]*50000+[2]*50000)
a=[];
while len(a)<100000:a+=[random.randint(1,2)]*random.randint(1,50)
a=a[:100000];a[0]=1;a[-1]=2;t(a)
t([1+(i%2) for i in range(100000)])
t([1]*99999+[2])
t([random.randint(1,2) for _ in range(100000)])
print(json.dumps(T))
