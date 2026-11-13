import sys
n=int(sys.stdin.read().split()[0])
print(sum(i*(i+2) for i in range(1,n-1))%(10**9+7))
