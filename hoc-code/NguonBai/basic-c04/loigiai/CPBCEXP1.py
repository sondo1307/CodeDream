import sys,re
s=sys.stdin.readline().strip()
tk=re.findall(r'\d+|[-+*/]',s)
terms=[];sign=1;cur=float(tk[0]);i=1;res=0.0
while i<len(tk):
    op=tk[i];v=float(tk[i+1]);i+=2
    if op=='*':cur*=v
    elif op=='/':cur/=v
    else:
        res+=sign*cur;sign=1 if op=='+' else -1;cur=v
res+=sign*cur
r='%.3f'%res
if r=='-0.000':r='0.000'
print(r)
