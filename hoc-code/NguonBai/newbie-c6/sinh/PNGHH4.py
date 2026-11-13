import sys,random
i=int(sys.argv[1]); random.seed(368000+i)
def sh(t): t=list(t); random.shuffle(t); return t
cases=[(1,1,1,1,1,1),(1,3,1,3,1,3),(3,1,2,2,2,1),(2,3,1,1,1,1),(4,2,2,2,2,2),(2,2,2,1,1,4),(10**6,)*6,(1,2,3,4,5,6),(2,5,3,2,3,3),(3,2,1,3,2,5),(1,1,2,2,3,3),(6,3,4,2,2,6)]
# (2,5),(2,3),(3,3): 2x5 + 2x3 -> ... ; L-shape: (3,2),(3,1),(2,5)? check
if i<len(cases): print(*cases[i])
else:
    S=random.randint(2,10**6)
    if i==12:
        # L-shape square: S x a on top, below split into b x (S-a) and (S-b) x (S-a)
        a=random.randint(1,S-1); b=random.randint(1,S-1)
        rs=[(S,a),(b,S-a),(S-b,S-a)]
    elif i==13:
        a=random.randint(1,S-1); b=random.randint(1,S-1); c=random.randint(1,10**6)
        rs=[(S,a),(S,b),(S,c)]
    else:
        W=random.randint(2,10**6);a=random.randint(1,W-1);H=random.randint(2,10**6);b=random.randint(1,H-1);c=random.randint(1,10**6)
        rs=[(W,c),(a,b),(W-a,b+1 if b+1<=10**6 else b-1)]
    random.shuffle(rs); print(*[x for r in rs for x in sh(r)])
