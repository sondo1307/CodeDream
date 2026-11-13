import sys
n=int(sys.stdin.read().split()[0])
print("%.5f"%sum((2*i-1)/(2*i) for i in range(1,n+1)))
