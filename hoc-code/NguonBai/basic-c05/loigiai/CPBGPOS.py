import sys
d=sys.stdin.buffer.read().split();n=int(d[0]);a=list(map(int,d[1:1+n]))
# P[i] prefix of doubled array; j good iff min(P[j+1..j+n]) - P[j] > 0
P=[0]*(2*n+1)
for i in range(2*n):P[i+1]=P[i]+a[i%n]
# suffix-window min via sliding window deque
from collections import deque
dq=deque();r=0
for i in range(1,2*n+1):
    while dq and P[dq[-1]]>=P[i]:dq.pop()
    dq.append(i)
    j=i-n
    if 0<=j<n:
        while dq[0]<=j:dq.popleft()
        if P[dq[0]]-P[j]>0:r+=1
print(r)
