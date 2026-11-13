import sys
d=list(map(int,sys.stdin.buffer.read().split()))
n,k=d[:2]
e=n//2
print(2*(e-k+1) if k<=e else 2*(k-e)-1)
