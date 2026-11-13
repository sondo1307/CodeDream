import sys
n=int(sys.stdin.read().split()[0])
c=0
for x in range(10000,100000):
    s=str(x)
    if len(set(s))<5 and sum(map(int,s))==n: c+=1
print(c)
