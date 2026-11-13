import sys
from functools import cmp_to_key
d=sys.stdin.read().split(); n=int(d[0]); m=int(d[1])
x=list(map(int,d[2:2+2*n:2])); y=list(map(int,d[3:3+2*n:2]))
def cmp(i,j):
    a=y[i]*x[j]; b=y[j]*x[i]
    if a!=b: return -1 if a>b else 1
    return i-j
k=[0]*n; tot=0
for i in sorted(range(n),key=cmp_to_key(cmp)):
    c=m//x[i]; k[i]=c; m-=c*x[i]; tot+=c*y[i]
print(tot); print('\n'.join(map(str,k)))
