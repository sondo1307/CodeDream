import sys
t=list(map(int,sys.stdin.read().split()))
pos,a,b,c=t
base={1:20000000,2:15000000,3:5000000}[pos]
s=base
if pos==1 and a>160: s+=(a-160)*200000
if pos in (1,2):
    if 1<=b<=5: s+=2000000
    elif b>5: s+=5000000
if c>=90: s+=base//10
elif c>=70: s+=base*5//100
print(s)
