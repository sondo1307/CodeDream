n=int(input());r=[]
for i in range(1,n+1):
    if i==n or i<=2: r.append('*'*i)
    else: r.append('*'+' '*(i-2)+'*')
print("\n".join(r))
