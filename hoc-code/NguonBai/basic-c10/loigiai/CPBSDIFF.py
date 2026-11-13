import sys
from collections import deque
def main():
    d=sys.stdin.buffer.read().split();n=int(d[0]);p=int(d[1]);q=int(d[2]);m=int(d[3]);k=int(d[4])
    a=[(p*i+q)%m for i in range(1,n+1)]
    mx=deque();mn=deque();l=0;tot=0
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
        tot+=r-l+1
    print(tot)
main()
