import sys
from math import gcd
a,b,c=map(int,sys.stdin.read().split())
cnt=0
x=1
while a*x<c:
    r=c-a*x
    if r%b==0 and gcd(x,r//b)==1: cnt+=1
    x+=1
print(cnt)
