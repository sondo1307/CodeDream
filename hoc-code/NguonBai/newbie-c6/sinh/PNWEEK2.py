import sys,random
i=int(sys.argv[1]); random.seed(363000+i)
def leap(y): return y%400==0 or (y%4==0 and y%100!=0)
def dim(m,y):
    if m==2: return 29 if leap(y) else 28
    return 30 if m in (4,6,9,11) else 31
fixed=[(1,1,2,2),(31,12,10**6,8),(1,3,2024,5),(28,2,2023,3),(1,3,1900,5),(29,2,2000,3),(28,2,1900,4),(1,1,2024,2),(31,12,1999,6),(30,4,2023,8),(1,5,2023,2),(31,1,999999,4)]
if i<len(fixed): d,m,y,k=fixed[i]
else:
    y=random.randint(2,10**6); m=random.randint(1,12); d=random.choice([1,dim(m,y),random.randint(1,dim(m,y))]); k=random.randint(2,8)
print(d,m,y,k)
