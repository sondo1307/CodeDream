import random,json
random.seed(251);T=[]
def t(r): T.append('%d\n%s'%(len(r),''.join('%d %d %d %d\n'%x for x in r)))
def rect(lo,hi):
    a,b=sorted(random.sample(range(lo,hi+1),2));c,d=sorted(random.sample(range(lo,hi+1),2));return (a,c,b,d)
T.append('3\n1 1 7 4\n3 1 6 6\n2 2 5 4\n')
t([(1,1,2,2)]);t([(1,1,30000,30000)]*3);t([(1,1,5,5),(2,2,3,3),(10,10,20,20)])
t([(i,i,100-i,100-i) for i in range(1,50)][::-1])
for _ in range(4): t([rect(1,20) for _ in range(random.randint(3,30))])
t([rect(1,1000) for _ in range(500)])
t([rect(1,30000) for _ in range(10000)])
t([(i,i,30000-i,30000-i) for i in range(1,10001)][::-1])
r=[];
for _ in range(200):
    x,y=random.randint(1,25000),random.randint(1,25000);k=random.randint(1,50)
    for i in range(k): r.append((x+i,y+i,x+2*k-i+random.randint(0,0),y+2*k-i))
random.shuffle(r);t(r[:10000])
t([rect(1,30) for _ in range(10000)])
t([(1,1,2,2)]*5000+[(1,1,3,3)]*5000)
print(json.dumps(T))
