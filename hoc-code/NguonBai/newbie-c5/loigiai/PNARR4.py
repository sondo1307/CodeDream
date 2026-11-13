import sys
d=sys.stdin.buffer.read().split()
n=int(d[0]);a=d[1:1+n]
r=[]
i,j=0,n-1
while i<=j:
    r.append(a[i])
    if i!=j: r.append(a[j])
    i+=1;j-=1
print(b' '.join(r).decode())
