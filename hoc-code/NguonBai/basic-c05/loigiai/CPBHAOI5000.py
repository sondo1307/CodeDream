import sys
from collections import Counter
d=sys.stdin.buffer.read().split();N=int(d[0]);K=int(d[1])
c=Counter(map(int,d[2:2+K]))
def cost(x):
    t=0
    for p,m in c.items():
        z=abs(x-p);t+=m*min(z,N-z)
    return t
# toi uu luon dat tai mot may co thi sinh; neu hoa, uu tien may nhieu thi sinh hon, roi so hieu nho hon
best=min(c,key=lambda p:(cost(p),-c[p],p))
print(best)
