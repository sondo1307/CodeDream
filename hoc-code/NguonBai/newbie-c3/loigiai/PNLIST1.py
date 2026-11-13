import sys
d=sys.stdin.buffer.read().split();n=int(d[0])
print("*".join(x.decode() for x in d[1:n+1]))
