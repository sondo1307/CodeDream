n,k=map(int,open(0).read().split())
lo=[];hi=[];i=1
while i*i<=n:
    if n%i==0:
        lo.append(i)
        if i*i!=n:hi.append(n//i)
    i+=1
d=lo+hi[::-1]
print(d[k-1] if k<=len(d) else -1)
