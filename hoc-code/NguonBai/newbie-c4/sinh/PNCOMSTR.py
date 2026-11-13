import sys, random, json
random.seed(295)
R=random.randint
def J(a): return ' '.join(map(str,a))
def arr(n,lo=-10**9,hi=10**9): return [R(lo,hi) for _ in range(n)]
T=[]
for s in ['a','abcdef','aaaaaaaaa','zzzzzzzzzaaaaaaaaa','abababab']: T.append(s+'\n')
def runs(L,al):
    out=[]; tot=0; prev=''
    while tot<L:
        c=random.choice(al)
        if c==prev: continue
        k=min(R(1,9),L-tot); out.append(c*k); tot+=k; prev=c
    return ''.join(out)
for L,al in [(10,'ab'),(30,'abc'),(50,'xyz'),(200,'abcdefghijklmnopqrstuvwxyz'),(1000,'ab'),(5000,'abcde'),(100000,'abcdefghijklmnopqrstuvwxyz'),(100000,'ab'),(99999,'qwe')]: T.append(runs(L,al)+'\n')
T.append(''.join(random.choice('ab') for _ in range(9))+'c'*9+'\n')
print(json.dumps(T))
