import sys
d=sys.stdin.buffer.read().split()
n=int(d[0]);a=d[1:1+n]
b=d[1+n:1+2*n]
print(' '.join(str(int(x)+int(y)) for x,y in zip(a,b)))
