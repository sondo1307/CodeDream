import sys
d=sys.stdin.buffer.read().split();n=int(d[0]);a=list(map(int,d[1:1+n]))
L=[0]*n;R=[0]*n;st=[]
for i in range(n):
    while st and a[st[-1]]>=a[i]: st.pop()
    L[i]=(st[-1]+2) if st else 1; st.append(i)
st=[]
for i in range(n-1,-1,-1):
    while st and a[st[-1]]>=a[i]: st.pop()
    R[i]=st[-1] if st else n; st.append(i)
print(' '.join(map(str,L)));print(' '.join(map(str,R)))
