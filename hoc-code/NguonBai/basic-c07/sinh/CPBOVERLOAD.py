import random,json
random.seed(173);T=[]
def inc(n,M):
    return sorted(random.sample(range(0,M+1),n))
def t(a,b): T.append('%d %d\n%s\n%s\n'%(len(a),len(b),' '.join(map(str,a)),' '.join(map(str,b))))
t([0],[0]);t([5],[3]);t([3],[5]);t([1,2,3],[10]);t([10],[1,2,3]);t([0,1,2,3,4],[5,6,7,8,9])
for n,m,M in [(5,5,20),(10,8,30),(20,30,50),(50,40,100),(100,100,1000),(1000,1000,10**9)]:
    t(inc(n,M),inc(m,M))
t(inc(12000,10**9),inc(12000,10**9));t(inc(22000,300000),inc(22000,300000))
t(list(range(0,50000,2)),list(range(1,50001,2)))
print(json.dumps(T))
