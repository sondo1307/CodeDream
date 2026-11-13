import sys
d=list(map(int,sys.stdin.buffer.read().split()))
a1,b1,a2,b2=d[:4]
print(1 if a1 in(a2,b2) or b1 in(a2,b2) else 0)
