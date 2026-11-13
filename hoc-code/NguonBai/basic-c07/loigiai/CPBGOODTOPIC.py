import sys
d=sys.stdin.buffer.read().split();n=int(d[0])
c=sorted(int(d[1+i])-int(d[1+n+i]) for i in range(n))
i,j,r=0,n-1,0
while i<j:
    if c[i]+c[j]>0: r+=j-i;j-=1
    else: i+=1
print(r)
