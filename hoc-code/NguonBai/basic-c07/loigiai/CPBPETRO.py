import sys
def main():
    dd=sys.stdin.buffer.read().split();n=int(dd[0]);k=int(dd[1]);d=list(map(int,dd[2:2+n]))
    def build(D):
        nxt=[0]*n
        j=0
        for p in range(n):
            if j<p+1: j=p+1
            while j<n and d[j]<=d[p]+D: j+=1
            nxt[p]=j
        def ok(p,q):
            m=nxt[p]
            return m>=q or d[m]>=d[q]-D
        INF=10**9
        h=[INF]*n
        for q in range(n-1,-1,-1):
            if d[n-1]-d[q]<=D: h[q]=0
            else:
                b=INF
                for j in range(q+1,n):
                    if h[j]<b and ok(q,j): b=h[j]
                h[q]=b+1
        g=[[h[q]<=c<=n-1-q for q in range(n)] for c in range(k)]
        first=[d[q]-d[0]<=D for q in range(n)]
        return g,ok,first
    def feas(D):
        g,ok,first=build(D)
        return any(first[q] and g[k-1][q] for q in range(n))
    cand=sorted(set([0]+[d[j]-d[i] for i in range(n) for j in range(i+1,n)]))
    lo,hi=0,len(cand)-1
    while lo<hi:
        mid=(lo+hi)//2
        if feas(cand[mid]): hi=mid
        else: lo=mid+1
    D=cand[lo]
    g,ok,first=build(D)
    res=[]
    q=next(q for q in range(n) if first[q] and g[k-1][q]);res.append(q)
    for c in range(k-2,-1,-1):
        q=next(j for j in range(q+1,n) if g[c][j] and ok(q,j));res.append(q)
    print("\n".join(str(x+1) for x in res))
main()
