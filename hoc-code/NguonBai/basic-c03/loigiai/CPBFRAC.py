import sys
n,k=map(int,sys.stdin.read().split()[:2])
a,b,c,d=0,1,1,n
i=1
while i<k:
    q=(n+b)//d
    a,b,c,d=c,d,q*c-a,q*d-b
    i+=1
print(f"{a}/{b}")
