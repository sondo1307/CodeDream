import sys
v=list(map(int,sys.stdin.read().split()));g=[v[0:3],v[3:6],v[6:9]]
r=0
for i in range(3):
    for j in range(3):
        nb=[g[a][b] for a in range(i-1,i+2) for b in range(j-1,j+2) if 0<=a<3 and 0<=b<3 and (a,b)!=(i,j)]
        r+=g[i][j]*len(nb)>=sum(nb)
print(r)
