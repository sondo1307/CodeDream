import sys
d=sys.stdin.buffer.read().split();n=int(d[0]);D=int(d[1])
f=sorted((int(d[2+2*i]),int(d[3+2*i])) for i in range(n))
i=0;s=0;b=0
for j in range(n):
    s+=f[j][1]
    while f[j][0]-f[i][0]>=D: s-=f[i][1];i+=1
    if s>b:b=s
print(b)
