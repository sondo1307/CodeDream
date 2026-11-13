import sys
d=sys.stdin.buffer.read().split()
n=int(d[0]);a=d[1:1+n];b=0
for i in range(n):
    for j in range(i,n):
        s=a[i:j+1]
        if j-i+1>b and s==s[::-1]:b=j-i+1
print(b)
