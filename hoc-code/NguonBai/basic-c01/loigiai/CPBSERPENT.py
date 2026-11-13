import sys
a,b=map(int,sys.stdin.read().split()[:2])
for L in range(1,500):
    v=a*10**(L+1)+b
    if v%89==0:
        N=v//89
        if N>0 and len(str(N))==L:
            print(N);break
