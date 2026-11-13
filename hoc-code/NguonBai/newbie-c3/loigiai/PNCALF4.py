import sys
n=int(sys.stdin.read().split()[0])
print(sum(i*(i+1) for i in range(1,n))%(10**9+7))
