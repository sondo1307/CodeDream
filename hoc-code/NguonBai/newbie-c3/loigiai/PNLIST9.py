import sys
d=sys.stdin.buffer.read().split()
n=int(d[0])
print(sum(x for x in map(int,d[1:1+n]) if x%5==1 and x%6))
