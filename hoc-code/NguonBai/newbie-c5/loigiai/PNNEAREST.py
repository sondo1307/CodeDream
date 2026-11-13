import sys
d=sys.stdin.buffer.read().split();n=int(d[0]);a=list(map(int,d[1:1+n]))
st=[];r=[]
for i in range(n):
    while st and a[st[-1]]>=a[i]: st.pop()
    r.append(st[-1]+1 if st else -1); st.append(i)
print(' '.join(map(str,r)))
