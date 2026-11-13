import sys
a,b=map(int,sys.stdin.read().split()[:2])
def pals(lim):
    res=[]
    for L in range(1,9):
        h=(L+1)//2
        for x in range(10**(h-1) if h>1 else 1,10**h):
            s=str(x)
            t=s+s[::-1][L%2:]
            v=int(t)
            if v<=lim: res.append(v)
    return res
def nd(x):
    c=0;p=2
    while p*p<=x:
        if x%p==0:
            c+=1
            while x%p==0: x//=p
        p+=1
    if x>1: c+=1
    return c
tot=0
for v in pals(b):
    if v>=a and nd(v)>=3: tot+=v
print(tot)
