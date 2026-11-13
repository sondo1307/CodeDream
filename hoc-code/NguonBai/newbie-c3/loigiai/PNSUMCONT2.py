n=int(open(0).read())
best=(n,1);k=1
while k*(k+1)//2<=n:
    r=n-k*(k-1)//2
    if r%k==0:best=(r//k,k)
    k+=1
a,k=best
print(" ".join(map(str,range(a,a+k))))
