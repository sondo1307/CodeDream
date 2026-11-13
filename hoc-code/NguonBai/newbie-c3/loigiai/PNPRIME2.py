n=int(input());s=[True]*(n+1);c=0
for i in range(2,n+1):
    if s[i]:
        c+=1
        for j in range(i*i,n+1,i): s[j]=False
print(c)
