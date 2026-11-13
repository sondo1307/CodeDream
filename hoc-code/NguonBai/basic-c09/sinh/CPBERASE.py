import random,json,subprocess
random.seed(241);T=[]
def t(s): T.append('%d\n'%len(s)+''.join('%d %d\n'%x for x in s))
def rs(lo,hi,mx):
    a=random.randint(lo,hi-1);b=random.randint(a+1,min(hi,a+mx));
    return (a,b) if random.random()<0.85 else (b,a)
t([(1,3),(3,5),(4,6),(8,9),(4,6)]);t([(-5,5)]);t([(1,2)]*5);t([(0,1),(1,2),(2,3),(3,4)]);t([(-10000,10000),(-10000,0),(0,10000)])
t([(i,i+3) for i in range(0,30)])
for m,lo,hi,mx in [(8,0,20,6),(15,-30,30,10),(40,-100,100,30),(100,-10000,10000,3000)]:
    t([rs(lo,hi,mx) for _ in range(m)])
t([rs(-10000,10000,5000) for _ in range(300)])
t([rs(-10000,10000,40) for _ in range(300)][:0] or [rs(-10000,10000,1500) for _ in range(300)])
t([rs(0,60,4) for _ in range(300)])
s=[];x=-9000
for i in range(45):
    s+=[(x,x+10),(x,x+10),(x+3,x+20)] if i<25 else [(x,x+20),(x+5,x+15)];x+=20
t(s[:300])
t([rs(-20,20,5) for _ in range(300)])
print(json.dumps(T))
