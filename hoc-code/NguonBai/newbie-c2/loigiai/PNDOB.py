import sys
d=list(map(int,sys.stdin.buffer.read().split()))
a=(d[2],d[1],d[0]);b=(d[5],d[4],d[3])
print(1 if a<b else 2)
