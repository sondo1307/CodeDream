n=int(input())
r=[]
for i in range(n):
    a,b=min(i,n-1-i),max(i,n-1-i)
    r.append('*' if a==b and n==1 else (' '*a+'*' if a==b else ' '*a+'*'+' '*(b-a-1)+'*'))
print('\n'.join(r))
