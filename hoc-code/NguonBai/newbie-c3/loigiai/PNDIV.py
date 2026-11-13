import sys
n=int(sys.stdin.read().split()[0])
c=0;d=1
while d*d<n:
    if n%d==0: c+=1
    d+=1
print(c)
