import sys
d=sys.stdin.buffer.read().split()
n=int(d[0]);v=list(map(int,d[1:1+2*n]))
print(sum(1 for i in range(n) if v[2*i+1]-v[2*i]>=2))
