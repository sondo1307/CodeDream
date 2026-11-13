import sys
d=sys.stdin.buffer.read().split()
n=int(d[0]);p=list(map(float,d[1:1+2*n]))
s=0.0
for i in range(n):
    j=(i+1)%n
    s+=p[2*i]*p[2*j+1]-p[2*j]*p[2*i+1]
print("%.6f"%(abs(s)/2))
