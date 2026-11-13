n=int(open(0).read());r=[];p=2
while p*p<=n:
    while n%p==0:r.append(p);n//=p
    p+=1
if n>1:r.append(n)
print(" ".join(map(str,r)))
