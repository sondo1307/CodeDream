import sys
d=sys.stdin.buffer.read().split()
n,k=int(d[0]),int(d[1]);a=list(map(int,d[2:2+n]))
b=c=0
for x in a:
    c=c+1 if x%k==0 else 0
    b=max(b,c)
print(b)
