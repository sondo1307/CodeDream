n=int(input())
r=[]
for i in range(n):
    if i==0 or i==n-1: r.append('*'*n)
    else: r.append(' '*(n-1-i)+'*')
print('\n'.join(r))
