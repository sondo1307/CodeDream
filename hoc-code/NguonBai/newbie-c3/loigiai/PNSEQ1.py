import sys
d=sys.stdin.buffer.read().split()
n=int(d[0]);a=list(map(int,d[1:1+n]))
b=c=1
for i in range(1,n):
    c=c+1 if a[i]==a[i-1] else 1
    b=max(b,c)
print(b)
