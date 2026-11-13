import random,json
random.seed(153);T=[]
G=10**9
def t(h,a): T.append('%d %d\n%s\n'%(len(a),h,'\n'.join(map(str,a))))
t(1,[5]);t(1,[1,2]);t(1,[1,3]);t(5,[7,7,7,7]);t(G,[-G,G]);t(G,[-G,0,G]);t(1,list(range(10,0,-1)));t(3,[-7,27,-5,26,28,-6])
for _ in range(4):
    n=random.randint(5,40);t(random.randint(1,10),[random.randint(-50,50) for _ in range(n)])
t(random.randint(1,10**7),[random.randint(-G,G) for _ in range(1000)])
t(1,[random.randint(-G,G) for _ in range(1000)])
t(2,[random.randint(-300,300) for _ in range(1000)])
print(json.dumps(T))
