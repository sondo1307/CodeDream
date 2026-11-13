import sys
from collections import Counter
d=sys.stdin.buffer.read().split();n=int(d[0])
A=Counter();B=Counter();AB=Counter()
for i in range(n):
    a,b,c=d[1+3*i],d[2+3*i],d[3+3*i]
    A[(a,c)]+=1;B[(b,c)]+=1;AB[(a,b,c)]+=1
f=lambda C:sum(x*(x-1)//2 for x in C.values())
print(f(A)+f(B)-2*f(AB))
