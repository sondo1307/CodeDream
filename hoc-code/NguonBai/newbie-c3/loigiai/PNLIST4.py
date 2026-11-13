import sys
d=sys.stdin.buffer.read().split();n=int(d[0])
a=list(map(int,d[1:n+1]))
print(sum(1 for x in a if x%2==0),sum(x for x in a if x%2))
