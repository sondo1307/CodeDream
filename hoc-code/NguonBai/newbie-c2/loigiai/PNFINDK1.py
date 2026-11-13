import sys
d=list(map(int,sys.stdin.buffer.read().split()))
n,k=d[:2]
o=(n+1)//2
print(2*k-1 if k<=o else 2*(k-o))
