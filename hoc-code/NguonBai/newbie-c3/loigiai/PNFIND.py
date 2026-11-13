n=int(input())
r=1%n;c=1
while r:
    r=(r*10+1)%n;c+=1
print(c)
