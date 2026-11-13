import sys
def main():
    d=sys.stdin.buffer.read().split();n=int(d[0]);a=list(map(int,d[1:1+n]))
    L=[0]*n;R=[0]*n;st=[]
    for i in range(n):
        x=a[i]
        while st and a[st[-1]]>=x: st.pop()
        L[i]=(st[-1]+2) if st else 1
        st.append(i)
    st=[]
    for i in range(n-1,-1,-1):
        x=a[i]
        while st and a[st[-1]]>=x: st.pop()
        R[i]=st[-1] if st else n
        st.append(i)
    sys.stdout.write(' '.join(map(str,L))+'\n'+' '.join(map(str,R))+'\n')
main()
