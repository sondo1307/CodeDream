import sys
d=sys.stdin.read().split(); n=int(d[0]); a=list(map(int,d[1:1+n]))
st=[]; out=[]
for i,v in enumerate(a):
    while st and st[-1]<i: st.pop(); out.append(')')
    out.append('('); st.append(i+v//2)
out.append(')'*len(st))
print(''.join(out))
