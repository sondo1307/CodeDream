m,n=map(int,input().split())
print('\n'.join(' '.join(str(j*m+i+1) for j in range(n)) for i in range(m)))
