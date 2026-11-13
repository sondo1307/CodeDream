import sys
n=int(sys.stdin.read().split()[0])
s=0;i=1
while i*i<=n:
  if n%i==0:
    s+=i
    if i!=n//i: s+=n//i
  i+=1
print(s)
