import random,json
random.seed(244);T=[]
def t(a,b): T.append('%d\n%s\n%d\n%s\n'%(len(a),' '.join(map(str,a)),len(b),' '.join(map(str,b))))
def rs(n,lo=-10**4,hi=10**4): return sorted(random.sample(range(lo,hi+1),n))
t([-5,100,1000,1005],[-12,1000,1001]);t([5],[5]);t([-3],[7]);t([1,2,3],[1,2,3]);t([-10000],[-10000,10000])
t([3,5,7,9,20,25,30,40,55,56,57,60,62],[1,4,7,11,14,25,44,47,55,57,100])
for n,m,lo,hi in [(10,10,-20,20),(30,20,-50,50),(100,150,-200,200)]: t(rs(n,lo,hi),rs(m,lo,hi))
t(rs(10000),rs(10000));t(rs(10000,0,10000),rs(5000,0,10000));t(rs(10000,-10000,-1),rs(10000,-10000,0))
t(list(range(-10000,0)),list(range(1,10001)));t(rs(1,-5,5),rs(10000));t(rs(3000,-4000,-1000),rs(3000,-3000,0))
print(json.dumps(T))
