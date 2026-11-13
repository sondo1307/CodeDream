n=int(open(0).read())
a,b=1,1
while b<n:a,b=b,a+b
print("YES" if b==n or a==n else "NO")
