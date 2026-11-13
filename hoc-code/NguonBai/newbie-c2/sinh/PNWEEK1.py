import json,random,subprocess,os
random.seed(132)
D=os.path.dirname(os.path.abspath(__file__))+'/..'
R=random.randint
T=[]
import datetime,calendar
L=[(1,1,2,None),(29,2,2024,None),(28,2,2023,None),(29,2,2000,None),(28,2,1900,None),(31,12,1000000,None),(1,1,1000000,None),(15,6,123457,None),(30,4,2025,None),(1,9,2025,None)]
for _ in range(5):L.append((R(1,28),R(1,12),R(2,10**6),None))
def wd(d,m,y):
    import math
    # Zeller-like via proleptic Gregorian ordinal mod 7 (works for any y)
    a=(14-m)//12;yy=y+4800-a;mm=m+12*a-3
    jdn=d+(153*mm+2)//5+365*yy+yy//4-yy//100+yy//400-32045
    return jdn%7  # 0=Mon
for d,m,y,_ in L:T.append("%d %d %d %d\n"%(d,m,y,wd(d,m,y)+2))
assert len(T)==15,len(T)
out=[]
for i in T:
    o=subprocess.run(['python3',D+'/loigiai/PNWEEK1.py'],input=i,capture_output=True,text=True).stdout
    out.append([i,o])
json.dump(out,open(D+'/test-sinh/PNWEEK1.json','w'),indent=1)
print('PNWEEK1',[o.strip().replace(chr(10),'/') for _,o in out])
