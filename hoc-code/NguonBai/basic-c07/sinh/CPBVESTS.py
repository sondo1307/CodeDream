import random,json
random.seed(155);T=[]
G=10**9
def t(x,y,a,b): T.append('%d %d %d %d\n%s\n%s\n'%(len(a),len(b),x,y,' '.join(map(str,sorted(a))),' '.join(map(str,sorted(b)))))
t(0,0,[1],[1]);t(0,0,[1],[2]);t(0,1,[1],[2]);t(G,G,[5,5,5],[1,G]);t(0,0,[3,3,3],[3,3]);t(1,0,[1,2,3,3,4],[1,3,5]);t(0,0,[G],[G])
for _ in range(5):
    t(random.randint(0,3),random.randint(0,3),[random.randint(1,20) for _ in range(random.randint(1,15))],[random.randint(1,20) for _ in range(random.randint(1,15))])
t(random.randint(0,10**4),random.randint(0,10**4),[random.randint(1,G) for _ in range(14000)],[random.randint(1,G) for _ in range(14000)])
t(2,3,[random.randint(1,10**5) for _ in range(23000)],[random.randint(1,10**5) for _ in range(23000)])
t(0,0,[random.randint(1,1000) for _ in range(30000)],[random.randint(1,1000) for _ in range(40000)])
print(json.dumps(T))
