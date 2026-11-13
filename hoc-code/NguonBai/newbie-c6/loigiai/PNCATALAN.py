import sys
n=int(sys.stdin.read().split()[0])
C=[1]*(n+2)
for i in range(2,n+1):
    C[i]=sum(C[j]*C[i-1-j] for j in range(i))
print(C[n])
