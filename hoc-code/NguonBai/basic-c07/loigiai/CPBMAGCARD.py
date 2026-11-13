import sys
from collections import deque
def main():
    d=sys.stdin.buffer.read().split()
    n=int(d[0])
    if n==0: print(0);return
    a=list(map(int,d[1:1+n]))
    pre=[0]*(n+1)
    for i in range(n):pre[i+1]=pre[i]+a[i]
    last={};L=0;dq=deque();best=None
    for r in range(n):
        x=a[r]
        if x in last and last[x]+1>L:L=last[x]+1
        last[x]=r
        # candidate start l in [L,r], use pre[l]
        while dq and pre[dq[-1]]>=pre[r]:dq.pop()
        dq.append(r)
        while dq[0]<L:dq.popleft()
        v=pre[r+1]-pre[dq[0]]
        if best is None or v>best:best=v
    print(best)
main()
