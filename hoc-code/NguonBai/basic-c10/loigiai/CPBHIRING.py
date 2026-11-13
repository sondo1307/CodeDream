import sys
def main():
    d=sys.stdin.buffer.read().split();n=int(d[0]);H=int(d[1]);S=int(d[2]);D=int(d[3])
    a=list(map(int,d[4:4+n]));C=H+D
    tot=S*sum(a);prev=0
    for x in a:
        if x>prev: tot+=C*(x-prev)
        prev=x
    st=[]
    for r in range(n):
        x=a[r]
        while st and a[st[-1]]<=x:
            mid=st.pop()
            if not st: break
            l=st[-1];hl=a[l]
            dep=(hl if hl<x else x)-a[mid]
            if dep>0:
                g=r-l-1;sv=C-S*g
                if sv>0: tot-=sv*dep
        st.append(r)
    print(tot)
main()
