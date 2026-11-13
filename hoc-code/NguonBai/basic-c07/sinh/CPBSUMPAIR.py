import random,json
random.seed(150);T=[]
def t(cs):
    s=[str(len(cs))]
    for l,r,a in cs: s.append('%d %d %d'%(len(a),l,r));s.append(' '.join(map(str,a)))
    T.append('\n'.join(s)+'\n')
G=10**9
t([(1,10,[5])]);t([(2,2,[1,1])]);t([(1,1,[1,1])]);t([(3,3,[1,2]),(1,2,[1,2])]);t([(1,G,[G,G,G])])
t([(G,G,[G//2]*4),(2,5,[3,3,3])]);t([(10,20,[1,2,3,4,5,6,7,8,9,10])])
for _ in range(4):
    cs=[]
    for _ in range(random.randint(1,6)):
        n=random.randint(1,20);l=random.randint(1,40);r=random.randint(l,45)
        cs.append((l,r,[random.randint(1,20) for _ in range(n)]))
    t(cs)
cs=[]
for _ in range(3000):
    l=random.randint(1,10);r=random.randint(l,20);cs.append((l,r,[random.randint(1,10) for _ in range(random.randint(1,10))]))
t(cs)
l=random.randint(1,G);r=random.randint(l,G);t([(l,r,[random.randint(1,G) for _ in range(28000)])])
t([(G//2,G,[random.randint(1,G//2) for _ in range(14000)]),(1,G,[random.randint(1,G//2) for _ in range(14000)])])
t([(5,5,[random.randint(1,4) for _ in range(28000)])])
print(json.dumps(T))
