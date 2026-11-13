import sys
d=list(map(int,sys.stdin.buffer.read().split()))
import math
n=d[0];s=math.isqrt(n)
if s*s<n:s+=1
print((s+1)**2)
