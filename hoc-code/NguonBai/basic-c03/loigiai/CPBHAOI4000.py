import sys
d=sys.stdin.buffer.read().split();n,k=int(d[0]),int(d[1])
c=0;s=0
for x in sorted(map(int,d[2:2+n])):
    if x<=0: continue
    if s+x>k: break
    s+=x;c+=1
print(c)
