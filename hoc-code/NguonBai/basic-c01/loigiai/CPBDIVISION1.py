import sys
def isprime(n):
    if n<2: return False
    for p in (2,3,5,7,11,13):
        if n%p==0: return n==p
    d=n-1; s=0
    while d%2==0: d//=2; s+=1
    for a in (2,3,5,7):
        x=pow(a,d,n)
        if x==1 or x==n-1: continue
        for _ in range(s-1):
            x=x*x%n
            if x==n-1: break
        else: return False
    return True
data=sys.stdin.buffer.read().split()
n=int(data[0]); cnt=0
for t in data[1:1+n]:
    a=int(t)
    # a! divisible by a^2  <=>  (a-1)! divisible by a
    if a==1 or (a!=4 and not isprime(a)): cnt+=1
print(cnt)
