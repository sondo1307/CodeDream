import sys
d=sys.stdin.buffer.read().split()
n=int(d[0]);a=list(map(int,d[1:1+n]))
print(sum((1 if i%2==0 else -1)*(2*i+1)*x for i,x in enumerate(a))%(10**9+7))
