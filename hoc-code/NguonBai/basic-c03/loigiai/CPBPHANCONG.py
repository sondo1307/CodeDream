import sys
def main():
    d=sys.stdin.buffer.read().split(); m=int(d[0]); n=int(d[1])
    cnt={}; tot=0
    for i in range(m):
        k=int(d[2+2*i]); t=int(d[3+2*i]); tot+=k
        q,r=divmod(k,t)
        if q: cnt[t]=cnt.get(t,0)+q
        if r: cnt[r]=cnt.get(r,0)+1
    cov=0
    for s in sorted(cnt,reverse=True):
        if n<=0: break
        u=min(n,cnt[s]); cov+=u*s; n-=u
    print(tot-cov)
main()
