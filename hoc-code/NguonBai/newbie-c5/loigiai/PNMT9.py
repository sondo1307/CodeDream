import sys
d=sys.stdin.buffer.read().split()
m,n=int(d[0]),int(d[1]);a=d[2:2+m*n];x1,y1,x2,y2=map(int,d[2+m*n:6+m*n])
print(sum(sum(map(int,a[i*n+y1-1:i*n+y2])) for i in range(x1-1,x2)))
