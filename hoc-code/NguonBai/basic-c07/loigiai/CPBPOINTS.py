import sys
d=sys.stdin.buffer.read().split();n=int(d[0]);D=int(d[1]);x=list(map(int,d[2:2+n]))
i=0;r=0
for k in range(n):
    while x[k]-x[i]>D: i+=1
    m=k-i;r+=m*(m-1)//2
print(r)
