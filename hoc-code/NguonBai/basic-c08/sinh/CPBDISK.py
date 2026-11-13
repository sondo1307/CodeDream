import random,json,sys
random.seed(205);T=[]
def count_opt(n,m,price,mask):
    full=(1<<m)-1; best=[float('inf'),0]
    def dfs(cov,cost,banned):
        if cost>best[0]: return
        if cov==full:
            if cost<best[0]: best[0]=cost;best[1]=1
            else: best[1]+=1
            return
        unc=full&~cov; low=unc&-unc; b=banned
        for i in sorted([i for i in range(n) if not (banned>>i)&1 and mask[i]&low],key=lambda i:price[i]):
            dfs(cov|mask[i],cost+price[i],b|(1<<i)); b|=1<<i
    dfs(0,0,0); return best
def mk(n,m,maxk,pmax):
    while True:
        disks=[]
        for _ in range(n):
            k=random.randint(1,min(maxk,m)); disks.append((random.randint(1,pmax),random.sample(range(1,m+1),k)))
        mask=[sum(1<<(s-1) for s in d[1]) for d in disks]
        cov=0
        for x in mask: cov|=x
        if cov!=(1<<m)-1: continue
        b=count_opt(n,m,[d[0] for d in disks],mask)
        if b[1]==1: return disks
def t(m,disks): T.append('%d %d\n'%(len(disks),m)+''.join('%d %d %s\n'%(p,len(s),' '.join(map(str,s))) for p,s in disks))
t(1,[(7,[1])]);t(3,[(5,[1,2,3])]);t(3,[(2,[1]),(2,[2]),(2,[3]),(7,[1,2,3])]);t(3,[(4,[1]),(2,[2]),(2,[3]),(7,[1,2,3])])
t(2,[(1000,[1]),(999,[2]),(1500,[1,2])])
for n,m,k,p in [(5,6,3,20),(8,10,4,50),(10,15,6,100),(15,20,8,1000),(20,30,10,1000),(25,40,15,1000),(29,60,15,1000),(29,60,15,100000),(29,50,12,10000),(29,60,15,1000)]:
    t(m,mk(n,m,k,p))
print(json.dumps(T))
