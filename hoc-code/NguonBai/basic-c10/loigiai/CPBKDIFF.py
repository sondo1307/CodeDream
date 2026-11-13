import sys
from collections import deque
def longest_end(a,k):
    n=len(a);res=[0]*n;mx=deque();mn=deque();l=0
    for r in range(n):
        x=a[r]
        while mx and a[mx[-1]]<=x: mx.pop()
        mx.append(r)
        while mn and a[mn[-1]]>=x: mn.pop()
        mn.append(r)
        while a[mx[0]]-a[mn[0]]>k:
            l+=1
            if mx[0]<l: mx.popleft()
            if mn[0]<l: mn.popleft()
        res[r]=r-l+1
    return res
def main():
    d=sys.stdin.buffer.read().split();n=int(d[0]);k=int(d[1]);a=list(map(int,d[2:2+n]))
    e=longest_end(a,k);s=longest_end(a[::-1],k)[::-1]
    pre=[0]*n;b=0
    for i in range(n):
        if e[i]>b: b=e[i]
        pre[i]=b
    suf=[0]*(n+1);b=0
    for i in range(n-1,-1,-1):
        if s[i]>b: b=s[i]
        suf[i]=b
    print(max(pre[i]+suf[i+1] for i in range(n-1)) if n>1 else n)
main()
