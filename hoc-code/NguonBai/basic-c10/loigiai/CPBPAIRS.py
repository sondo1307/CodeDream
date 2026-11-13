import sys
def main():
    d=sys.stdin.buffer.read().split();n=int(d[0]);h=d[1:1+n]
    st=[];cnt=0
    for t in h:
        x=int(t)
        while st and st[-1]<x: st.pop();cnt+=1
        if st:
            cnt+=1
            if st[-1]==x: st.pop()
        st.append(x)
    print(cnt)
main()
