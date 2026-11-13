import sys
d=list(map(int,sys.stdin.buffer.read().split()))
import math
n=d[0]
sq=n>=0 and math.isqrt(n)**2==n
a=abs(n);c=round(a**(1/3))
cu=any((c+i)**3==a for i in(-1,0,1))
print(6 if sq and cu else 2 if sq else 3 if cu else 0)
