n=int(input())
c=0;q=[6,8]
while q:
    x=q.pop()
    if x<=n:
        c+=1;q+=[x*10+6,x*10+8]
print(c)
