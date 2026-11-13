import sys,re
from fractions import Fraction as F
s=sys.stdin.readline().strip()
tk=re.findall(r'\d+|[-+*:/]',s)
# build operands: num / den
ops=[];vals=[];i=0
def rd():
    global i
    v=F(int(tk[i]));i+=1
    while i<len(tk) and tk[i]=='/':
        v/=int(tk[i+1]);i+=2
    return v
cur=rd();res=F(0);sign=1
while i<len(tk):
    op=tk[i];i+=1;v=rd()
    if op=='*':cur*=v
    elif op==':':cur/=v
    else:res+=sign*cur;sign=1 if op=='+' else -1;cur=v
res+=sign*cur
print('%d/%d'%(res.numerator,res.denominator))
