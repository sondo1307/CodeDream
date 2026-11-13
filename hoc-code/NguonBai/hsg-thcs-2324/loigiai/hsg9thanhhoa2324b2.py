import sys
n=int(sys.stdin.read().split()[0])
k=(n-1)//2
print(k*n-k*(k+1))
