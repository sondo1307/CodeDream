import random,json,re
from fractions import Fraction as F
random.seed(78);T=[]
def ev(s):
    tk=re.findall(r'\d+|[-+*:/]',s);i=0;cur=None;res=F(0);sign=1;mx=0
    def rd(i):
        return F(int(tk[i]),int(tk[i+2])),i+3
    cur,i=rd(0)
    while i<len(tk):
        op=tk[i];v,i=rd(i+1)
        if op=='*':cur*=v
        elif op==':':cur/=v
        else:res+=sign*cur;sign=1 if op=='+' else -1;cur=v
        mx=max(mx,abs(cur.numerator),cur.denominator,abs(res.numerator),res.denominator)
    res+=sign*cur
    return res,mx
def add(s):
    r,mx=ev(s)
    if r>0 and r.denominator>1 and mx<10**12 and r.numerator<10**12:T.append(s+'\n');return True
for s in ['1/2','2/4','1/2+1/3','3/4*2/9','1/2:3/4','5/6-1/3','7/3-2/1','2/3:4/1*1/5']:add(s)
while len(T)<13:
    n=random.randint(1,7);fr=lambda:'%d/%d'%(random.randint(1,20),random.randint(1,20))
    s=fr()
    for _ in range(n):s+=random.choice('+-*:')+fr()
    add(s)
while len(T)<15:
    fr=lambda:'%d/%d'%(random.randint(1,3),random.choice([1,2,3,4,6]))
    s=fr()
    for _ in range(120):s+=random.choice('+++--**::')+fr()
    if len(s)<=1000:add(s)
print(json.dumps(T))
