import random,json
random.seed(315);T=[]
def t(s): T.append(f"{len(s)}\n"+"".join(f"{a} {b}\n" for a,b in s))
t([(1,1)]);t([(5,5),(5,5),(5,5)]);t([(1,3),(4,5),(5,7),(3,4)]);t([(1,4),(3,5),(6,7)]);t([(1,10**9),(2,3),(10**9,10**9)])
t([(i,i) for i in range(1,11)]);t([(2*i,2*i+1) for i in range(10,0,-1)])
for _ in range(3):
    n=random.randint(5,30);s=[]
    for _ in range(n): l=random.randint(1,60);s.append((l,l+random.randint(0,4)))
    t(s)
n=15000;s=[]
for _ in range(n): l=random.randint(1,10**9-10);s.append((l,l+random.randint(0,10)))
t(s)
t([(2*i+1,2*i+1) for i in range(n)])
s=[(2*i+1,2*i+1) for i in range(n-1)];s.append((1,10**9));t(s)
s=[];
for _ in range(n): l=random.randint(1,3*10**5);s.append((l,l+random.randint(0,2)))
t(s)
s=[(3*i+1,3*i+2) for i in range(n//2)];random.shuffle(s);s+= [(3*i+2,3*i+4) for i in range(n//2)];t(s)
print(json.dumps(T))
