import sys
lines=sys.stdin.read().split('\n')
n,m=map(int,lines[0].split())
mp={}
for i in range(1,n+1):
    p=lines[i].split()
    mp[int(p[0])]=p[1]
out=[]
for i in range(n+1,n+1+m):
    out.append(mp.get(int(lines[i]),'Not found'))
print('\n'.join(out))
