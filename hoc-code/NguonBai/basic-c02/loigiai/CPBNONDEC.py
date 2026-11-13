import sys
d=sys.stdin.buffer.read().split()
n=int(d[0]); a=list(map(int,d[1:1+n]))
tri=set(); k=1
while k*(k+1)//2<=10**8: tri.add(k*(k+1)//2); k+=1
best=cur=0; prev=None
for x in a:
    if x in tri:
        if cur>0 and x>=prev: cur+=1
        else: cur=1
        prev=x
    else: cur=0
    if cur>best: best=cur
print(best)
