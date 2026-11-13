import sys
n=int(sys.stdin.read().split()[0])
print(*range(n if n%2 else n-1,0,-2))
