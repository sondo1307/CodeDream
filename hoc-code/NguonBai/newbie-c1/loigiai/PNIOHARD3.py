from math import isqrt
x=int(input())
print(isqrt(x)**2)
c=round(x**(1/3))
while c**3<x:c+=1
while c>0 and (c-1)**3>=x:c-=1
print(c**3)
e=round(x**(1/3))+2
e+=e%2
while e**3>=x:e-=2
print(e**3)
s=isqrt(x)+1
s+=1-s%2
print(s*s)
