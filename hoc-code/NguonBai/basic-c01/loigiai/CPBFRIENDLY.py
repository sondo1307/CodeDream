import sys
from math import gcd
k=int(sys.stdin.read().split()[0])
print(sum(1 for m in range(1,k+1) if gcd(m,int(str(m)[::-1]))==1))
