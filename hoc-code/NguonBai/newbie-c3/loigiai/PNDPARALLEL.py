n,m=map(int,input().split())
r=[]
for i in range(n):
    p=' '*(n-1-i)
    if i==0 or i==n-1 or m==1: r.append(p+'*'*m)
    else: r.append(p+'*'+' '*(m-2)+'*')
print('\n'.join(r))
