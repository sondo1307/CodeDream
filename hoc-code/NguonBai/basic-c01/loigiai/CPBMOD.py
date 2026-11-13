import sys
m,n,k=map(int,sys.stdin.read().split())
print(str(pow(m,n,10**k)).zfill(k))
