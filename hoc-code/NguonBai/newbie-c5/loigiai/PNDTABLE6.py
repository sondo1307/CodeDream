m,n=map(int,input().split())
o=[]
for r in range(m):  # r = index from bottom
    row=[r*n+j+1 for j in range(n)]
    if r%2: row.reverse()
    o.append(' '.join(map(str,row)))
o.reverse();print('\n'.join(o))
