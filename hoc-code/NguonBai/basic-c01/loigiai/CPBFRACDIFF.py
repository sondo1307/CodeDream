import sys
from math import gcd
a,b,c,d=map(int,sys.stdin.read().split())
x=a*d-c*b; y=b*d
g=gcd(abs(x),y)
print(x//g,y//g)
