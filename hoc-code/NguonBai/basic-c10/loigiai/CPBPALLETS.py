import sys
def main():
    d=sys.stdin.buffer.read().split();n=int(d[0]);a=list(map(int,d[1:1+n]))+[0]
    st=[];best=0
    for i in range(n+1):
        x=a[i];start=i
        while st and st[-1][1]>=x:
            s,h=st.pop();w=i-s
            v=h if w>=h else 0
            if v>best: best=v
            start=s
        st.append((start,x))
    print(best)
main()
