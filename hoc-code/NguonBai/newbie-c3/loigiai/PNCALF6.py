import sys
n=int(sys.stdin.read().split()[0])
print(sum((2*k-1)*(2*k)*(2*k+1) for k in range(1,n))%(10**9+7))
