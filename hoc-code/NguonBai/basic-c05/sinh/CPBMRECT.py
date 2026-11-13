import random,json
import numpy as np
random.seed(117);T=[]
def nopt(a):
    n=len(a);A=np.array(a,dtype=np.int64);C=np.zeros((n+1,n),dtype=np.int64);C[1:]=np.cumsum(A,axis=0)
    iu=np.triu_indices(n+1,1);best=None;cnt=0
    for r1 in range(n):
        S=C[r1+1:]-C[r1];P=np.zeros((S.shape[0],n+1),dtype=np.int64);P[:,1:]=np.cumsum(S,axis=1)
        V=P[:,iu[1]]-P[:,iu[0]];m=int(V.max());c=int((V==m).sum())
        if best is None or m>best:best=m;cnt=c
        elif m==best:cnt+=c
    return cnt
def t(a,force=False):
    if not force and nopt(a)!=1:return False
    T.append('%d\n%s\n'%(len(a),'\n'.join(' '.join(map(str,r)) for r in a)));return True
def gen(n,lo,hi):
    while True:
        a=[[random.randint(lo,hi) for _ in range(n)] for _ in range(n)]
        if t(a):return
t([[7]]);t([[-5]]);t([[1,-2],[-3,4]]);t([[-1,-2],[-3,-4]]);t([[100000]*3 for _ in range(3)])
gen(3,-10,10);gen(5,-10,10);gen(6,-100000,100000);gen(8,-5,3);gen(10,-100,100)
gen(20,-1000,1000);gen(50,-100000,100000)
a=[[-100000]*100 for _ in range(100)];a[37][59]=-99999;t(a)
gen(100,-100000,100000);gen(100,-100000,90000)
print(json.dumps(T))
