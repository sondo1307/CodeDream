v=list(map(int,input().split()))
nb=[(1,2),(0,2),(1,3),(2,4),(3,2)]
print(sum(v[i]>=v[p] and v[i]>=v[q] for i,(p,q) in enumerate(nb)))
