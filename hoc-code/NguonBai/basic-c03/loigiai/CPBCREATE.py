import sys
from functools import cmp_to_key
t=int(sys.stdin.read().split()[0]);p=[];x=2
while x*x<=t:
    while t%x==0: p.append(str(x));t//=x
    x+=1
if t>1: p.append(str(t))
p.sort(key=cmp_to_key(lambda a,b:-1 if a+b>b+a else (1 if a+b<b+a else 0)))
print("".join(p))
