import sys
d=sys.stdin.buffer.read().split()
n=int(d[0]);a=list(map(int,d[1:1+n]))
b=c=0
for x in a:
    c=c+1 if x>0 else 0
    b=max(b,c)
print(b)
