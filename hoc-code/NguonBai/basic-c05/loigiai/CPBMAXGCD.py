import sys
from math import gcd
d=sys.stdin.buffer.read().split();n=int(d[0]);a=list(map(int,d[1:1+n]))
pre=[0]*(n+1);suf=[0]*(n+2)
for i in range(n):pre[i+1]=gcd(pre[i],a[i])
for i in range(n-1,-1,-1):suf[i+1]=gcd(suf[i+2],a[i])
print(max(gcd(pre[i],suf[i+2]) for i in range(n)))
