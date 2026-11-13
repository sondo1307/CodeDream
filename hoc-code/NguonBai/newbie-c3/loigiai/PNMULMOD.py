import sys
a,b,c=map(int,sys.stdin.read().split()[:3])
t=1%c
for i in range(a,b+1): t=t*i%c
print(t)
