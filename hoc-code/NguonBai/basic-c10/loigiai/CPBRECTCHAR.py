import sys
from itertools import combinations
def count(g,m,n,ok):
    h=[0]*n;tot=0
    for r in g:
        for j in range(n): h[j]=h[j]+1 if ok[r[j]] else 0
        st=[];cnt=[0]*n
        for j in range(n):
            x=h[j]
            while st and h[st[-1]]>=x: st.pop()
            if st:
                pj=st[-1];c=cnt[pj]+x*(j-pj)
            else: c=x*(j+1)
            cnt[j]=c;tot+=c;st.append(j)
    return tot
def main():
    d=sys.stdin.buffer.read().split();m=int(d[0]);n=int(d[1])
    g=[[c-65 for c in d[2+i][:n]] for i in range(m)]
    coef={1:6,2:-3,3:1};ans=0
    for s in (1,2,3):
        for T in combinations(range(5),s):
            ok=[t in T for t in range(5)]
            ans+=coef[s]*count(g,m,n,ok)
    print(ans)
main()
