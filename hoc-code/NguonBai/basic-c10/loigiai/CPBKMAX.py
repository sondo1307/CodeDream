import sys
def main():
    d=sys.stdin.buffer.read().split();n=int(d[0]);a=list(map(int,d[1:1+n]))
    L=[0]*n;R=[0]*n;st=[]
    for i in range(n):
        x=a[i]
        while st and a[st[-1]]>=x: st.pop()
        L[i]=st[-1]+1 if st else 0
        st.append(i)
    st=[]
    for i in range(n-1,-1,-1):
        x=a[i]
        while st and a[st[-1]]>=x: st.pop()
        R[i]=st[-1]-1 if st else n-1
        st.append(i)
    best=-1;bi=bj=0
    for i in range(n):
        w=a[i]*(R[i]-L[i]+1)
        if w>best: best=w;bi=L[i];bj=R[i]
    print(best,bi+1,bj+1)
main()
