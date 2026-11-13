import sys
d,m,y,k=map(int,sys.stdin.read().split())
def leap(y): return y%400==0 or (y%4==0 and y%100!=0)
def dim(m,y):
    if m==2: return 29 if leap(y) else 28
    return 30 if m in (4,6,9,11) else 31
# previous
pd,pm,py=d-1,m,y
if pd==0:
    pm-=1
    if pm==0: pm=12; py-=1
    pd=dim(pm,py)
nd,nm,ny=d+1,m,y
if nd>dim(m,y):
    nd=1; nm+=1
    if nm==13: nm=1; ny+=1
pk=k-1 if k>2 else 8
nk=k+1 if k<8 else 2
print(pd,pm,py,pk)
print(nd,nm,ny,nk)
