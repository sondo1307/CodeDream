n=int(input())
k=n//2
def row(i):
    return ' '*(k-i)+'*' if i==0 else ' '*(k-i)+'*'+' '*(2*i-1)+'*'
print('\n'.join(row(min(i,n-1-i)) for i in range(n)))
