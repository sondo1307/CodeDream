import sys
d=sys.stdin.buffer.read().split()
n=int(d[0]);a=list(map(int,d[1:1+n]))
print(sum((i+1)*(i+2)//2*x for i,x in enumerate(a))%(10**9+7))
