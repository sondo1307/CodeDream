import sys
d=list(map(int,sys.stdin.buffer.read().split()));n=d[0]
x=y=z=0
for i in range(n):
    a,b,c=d[1+3*i:4+3*i];x,y,z=a+max(y,z),b+max(x,z),c+max(x,y)
print(max(x,y,z))
