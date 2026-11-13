import sys
n=int(sys.stdin.read().split()[0])
c=0
for x in range(max(1,n-100),n):
    if x+sum(map(int,str(x)))==n: c+=1
print(c)
