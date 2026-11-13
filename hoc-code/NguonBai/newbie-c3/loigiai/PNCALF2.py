import sys
n=int(sys.stdin.read().split()[0])
print("%.5f"%sum(1.0/(i*i*i) for i in range(1,n+1)))
