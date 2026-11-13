n=int(input())
i=2;ok=n>1
while i*i<=n:
    if n%i==0: ok=False;break
    i+=1
print("YES" if ok else "NO")
