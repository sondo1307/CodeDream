import sys
n=int(sys.stdin.read().split()[0])
c=0
for x in range(100,1000):
    a,b,d=x//100,x//10%10,x%10
    if a>d and (a*b*d)%n==0: c+=1
print(c)
