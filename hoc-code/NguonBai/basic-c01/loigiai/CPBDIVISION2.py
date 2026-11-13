import sys
n=int(sys.stdin.read().split()[0])
ps=[2,3,5,7]; tot=0
for mask in range(16):
    p=1;bits=0
    for i in range(4):
        if mask>>i&1: p*=ps[i]; bits+=1
    tot+= (-1)**bits*(n//p)
print(tot)
