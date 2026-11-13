import sys
d=list(map(int,sys.stdin.buffer.read().split()));n,M=d[0],d[1]
f=[0]*(M+1)
for i in range(n):
    a,b=d[2+2*i],d[3+2*i]
    for v in range(M,b-1,-1):
        if f[v-b]+a>f[v]:f[v]=f[v-b]+a
print(f[M])
