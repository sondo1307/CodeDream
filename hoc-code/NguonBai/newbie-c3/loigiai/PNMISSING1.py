import sys
d=sys.stdin.buffer.read().split()
n,m=int(d[0]),int(d[1])
s=set(map(int,d[2:2+m]))
r=[str(i) for i in range(1,n+1) if i not in s]
if r:print(" ".join(r))
