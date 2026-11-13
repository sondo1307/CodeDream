import sys
a,b,c=map(int,sys.stdin.read().split()[:3])
print((-(a+b))%c)
