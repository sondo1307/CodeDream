import sys
d=sys.stdin.buffer.read().split()
n=int(d[0]);a=list(map(int,d[1:1+n]))
b=c=0
for i in range(n):
    if a[i]==0:c=0
    elif i>0 and c>0 and (a[i]>0)!=(a[i-1]>0):c+=1
    else:c=1
    b=max(b,c)
print(b)
