import sys
n,k=map(int,sys.stdin.read().split())
M=10**9+7
if k>n: print(0)
else:
    num=1;den=1
    for i in range(k):
        num=num*(n-i)%M; den=den*(i+1)%M
    print(num*pow(den,M-2,M)%M)
