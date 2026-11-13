import sys
d=sys.stdin.buffer.read().split()
n=int(d[0]); a=list(map(int,d[1:1+n]))
best=0;cnt=0;cur=0;prev=0
for x in a:
    if x==0: cur=0
    elif cur>0 and (x>0)!=(prev>0): cur+=1
    else: cur=1
    prev=x
    if cur>best: best=cur;cnt=1
    elif cur==best and cur>0: cnt+=1
print(cnt,best)
