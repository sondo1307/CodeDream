import sys
d=sys.stdin.read().split()
n=int(d[0])
names=['Bessie','Elsie','Daisy','Gertie','Annabelle','Maggie','Henrietta']
t={x:0 for x in names}
for i in range(n): t[d[1+2*i]]+=int(d[2+2*i])
M=min(t.values())
rest=[v for v in t.values() if v>M]
if not rest: print('Tie')
else:
    m2=min(rest); w=[k for k in names if t[k]==m2]
    print(w[0] if len(w)==1 else 'Tie')
