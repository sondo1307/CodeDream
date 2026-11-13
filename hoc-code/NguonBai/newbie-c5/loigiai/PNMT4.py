import sys
d=sys.stdin.buffer.read().split()
m,n=int(d[0]),int(d[1]);a=d[2:2+m*n];x,y=int(d[2+m*n])-1,int(d[3+m*n])-1
g=lambda i,j:a[i*n+j].decode()
print(" ".join(g(i,y) for i in range(x,-1,-1)))
print(" ".join(g(x,j) for j in range(y,n)))
print(" ".join(g(i,y) for i in range(x,m)))
print(" ".join(g(x,j) for j in range(y,-1,-1)))
