import sys
n=int(sys.stdin.read().split()[0])
s=0;i=1
while i*i<=n:
  if n%i==0:
    if i%2: s+=i
    j=n//i
    if j!=i and j%2: s+=j
  i+=1
print(s)
