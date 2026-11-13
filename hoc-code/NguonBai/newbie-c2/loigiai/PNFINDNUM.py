import sys
d=list(map(int,sys.stdin.buffer.read().split()))
n,k,t=d[:3]
print(n//2);print((n+1)//2);print(2*k);print(2*t-1)
