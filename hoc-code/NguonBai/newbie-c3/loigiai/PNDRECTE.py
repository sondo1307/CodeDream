m,n=map(int,input().split())
r=[]
for i in range(m):
    if i==0 or i==m-1 or n<=2: r.append('*'*n)
    else: r.append('*'+' '*(n-2)+'*')
print("\n".join(r))
