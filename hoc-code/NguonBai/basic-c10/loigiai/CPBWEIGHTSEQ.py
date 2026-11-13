import sys
def contrib(a):
    # sum over subarrays of max
    n=len(a);L=[0]*n;st=[]
    for i in range(n):
        x=a[i]
        while st and a[st[-1]]<x: st.pop()
        L[i]=i-(st[-1] if st else -1);st.append(i)
    st=[];tot=0
    for i in range(n-1,-1,-1):
        x=a[i]
        while st and a[st[-1]]<=x: st.pop()
        tot+=x*L[i]*((st[-1] if st else n)-i);st.append(i)
    return tot
def main():
    d=sys.stdin.buffer.read().split();n=int(d[0]);a=list(map(int,d[1:1+n]))
    print(contrib(a)+contrib([-x for x in a]))
main()
