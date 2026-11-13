import sys
d=sys.stdin.buffer.read().split()
import bisect
n,M=int(d[0]),int(d[1]);a=sorted(map(int,d[2:2+n]));r=0
for i in range(n):
    for j in range(i+1,n):
        r+=n-max(j+1,bisect.bisect_left(a,M-a[i]-a[j],j+1))
print(r)
