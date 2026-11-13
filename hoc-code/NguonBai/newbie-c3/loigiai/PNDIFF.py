import sys
d=sys.stdin.buffer.read().split();n=int(d[0]);a=list(map(int,d[1:n+1]))
print(max(abs(a[i+1]-a[i]) for i in range(n-1)))
