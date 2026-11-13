import sys
d=sys.stdin.buffer.read().split();n=int(d[0]);T=int(d[1]);a=list(map(int,d[2:2+n]))
i=0;s=0;b=0
for j in range(n):
    s+=a[j]
    while s>T: s-=a[i];i+=1
    if j-i+1>b:b=j-i+1
print(b)
