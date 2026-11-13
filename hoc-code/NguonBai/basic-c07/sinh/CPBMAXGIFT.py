import random,json
random.seed(152);T=[]
G=10**9
def t(x,a): T.append('%d %d\n%s\n'%(len(a),x,' '.join(map(str,a))))
t(2,[1,1]);t(3,[1,1]);t(10,[5,5]);t(10,[5,6,4]);t(G,[1,G-1,G,G]);t(G,[G//2,G//2,G]);t(7,[1,2,3,4,5,6,7,8])
for _ in range(5):
    n=random.randint(2,25);a=[random.randint(1,30) for _ in range(n)];s=sorted(a);t(random.randint(s[0]+s[1],60),a)
a=[random.randint(1,G) for _ in range(28000)];t(random.randint(G//2,G),a)
a=[random.randint(1,G//2) for _ in range(30000)];t(G,a)
a=[random.randint(1,10**6) for _ in range(40000)];t(1234567,a)
print(json.dumps(T))
