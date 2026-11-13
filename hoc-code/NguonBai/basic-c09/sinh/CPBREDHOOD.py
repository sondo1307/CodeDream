import random,json
random.seed(243);T=[]
def ds(w,h,n):
    s=set()
    while len(s)<n:
        p=(random.randint(0,w),random.randint(0,h))
        if p!=(0,0) and p!=(w,h): s.add(p)
    s=list(s);return (w,h,s)
def t(L): T.append(''.join('%d %d\n%d\n'%(w,h,len(s))+''.join('%d %d\n'%p for p in s) for w,h,s in L)+'0 0\n')
t([(1,1,[]),(1,1,[(0,1),(1,0)]),(3,3,[(1,0),(1,1),(1,2),(2,2),(3,2)])])
t([(1,1,[])]);t([(100,100,[])]);t([(1,100,[]),(100,1,[(50,0)])]);t([(5,5,[(0,1),(1,0)])])
t([ds(random.randint(1,6),random.randint(1,6),random.randint(0,5)) for _ in range(5)])
t([ds(random.randint(1,20),random.randint(1,20),random.randint(0,30)) for _ in range(5)])
t([ds(100,100,100)]);t([ds(100,100,random.randint(0,10)) for _ in range(10)])
t([ds(random.randint(1,100),random.randint(1,100),random.randint(0,100)) for _ in range(10)])
t([(10,10,[(i,i) for i in range(1,10)])]);t([(10,10,[(0,1),(1,0),(1,1)])])
t([ds(2,2,1) for _ in range(5)]);t([(100,100,[(x,0) for x in range(1,101)])])
t([ds(3,3,random.randint(0,14)) for _ in range(8)])
print(json.dumps(T))
