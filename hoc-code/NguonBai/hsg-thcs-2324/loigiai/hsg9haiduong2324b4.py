import sys
m,n=map(int,sys.stdin.read().split()[:2])
P=2*m
good=[k for k in range(1,P+1) if (k*(k+1)//2)%m==0]
q,r=divmod(n,P)
print(q*len(good)+sum(1 for k in good if k<=r))
