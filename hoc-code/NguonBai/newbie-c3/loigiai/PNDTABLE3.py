n=int(input())
print('\n'.join(' '.join(map(str,range(i,2*i))) for i in range(1,n+1)))
