n=int(input())
k=n//2
r=[]
for t in range(n):
    i=min(t,n-1-t)
    if i==0: r.append(' '*k+'*'*n)
    else: r.append(' '*(k-i)+'*'+' '*(n+2*i-2)+'*')
print('\n'.join(r))
