import sys
a,b,k=map(int,sys.stdin.read().split()[:3])
print(b//k-(a-1)//k)
