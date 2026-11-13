import sys
d=sys.stdin.buffer.read().split();n=int(d[0]);x=int(d[1])
a=sorted(map(int,d[2:2+n]));i,j,b=0,n-1,0
while i<j:
    s=a[i]+a[j]
    if s<=x:
        if s>b:b=s
        i+=1
    else: j-=1
print(b)
