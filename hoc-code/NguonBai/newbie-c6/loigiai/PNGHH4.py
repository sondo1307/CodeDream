import sys
from itertools import permutations
v=list(map(int,sys.stdin.read().split()))
R=[(v[0],v[1]),(v[2],v[3]),(v[4],v[5])]
best=-1
for p in permutations(range(3)):
    r1,r2,r3=R[p[0]],R[p[1]],R[p[2]]
    for (w1,h1) in (r1,r1[::-1]):
        for (w2,h2) in (r2,r2[::-1]):
            if w1!=w2: continue
            B=(w1,h1+h2)
            for (bw,bh) in (B,B[::-1]):
                for (w3,h3) in (r3,r3[::-1]):
                    if bw==w3:
                        best=max(best,1 if bw==bh+h3 else 0)
print(best)
