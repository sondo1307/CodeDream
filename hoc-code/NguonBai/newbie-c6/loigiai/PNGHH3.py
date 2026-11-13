import sys
a,b,c,d=map(int,sys.stdin.read().split())
best=-1
for (w1,h1) in ((a,b),(b,a)):
    for (w2,h2) in ((c,d),(d,c)):
        if w1==w2:
            best=max(best,1 if w1==h1+h2 else 0)
print(best)
