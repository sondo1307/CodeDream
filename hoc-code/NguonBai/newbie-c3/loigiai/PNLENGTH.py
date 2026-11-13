import sys,math
d=sys.stdin.buffer.read().split()
n=int(d[0]);p=list(map(int,d[1:1+2*n]))
s=0.0
for i in range(1,n):
    s+=math.hypot(p[2*i]-p[2*i-2],p[2*i+1]-p[2*i-1])
print("%.6f"%s)
