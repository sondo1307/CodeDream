n=int(input())
print('\n'.join(' '.join(map(str,range(i*n+1,i*n+n+1))) for i in range(n)))
