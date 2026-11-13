import random,json
random.seed(101);T=[]
def t(k,a,b): T.append('%d %d %d\n%s\n%s\n'%(k,len(a),len(b),' '.join(map(str,a)),' '.join(map(str,b))))
R=lambda n,m:[random.randint(1,m) for _ in range(n)]
t(1,[5],[3]);t(1,[3],[5]);t(1,[4],[4]);t(5,[1,2,3],[1,2,3]);t(1,[10,10,10],[1,1,1,1,1,1])
t(2,[100],[1,1,1,1,1])
for _ in range(5):
    t(random.randint(1,5),R(random.randint(1,8),20),R(random.randint(1,8),20))
t(1,R(15000,10**9),R(15000,10**9))
t(100000,R(15000,10**9),R(15000,10**9))
t(7,R(15000,1000),R(15000,1000))
t(3,[10**9]*10000,R(30000,10**4))
print(json.dumps(T))
