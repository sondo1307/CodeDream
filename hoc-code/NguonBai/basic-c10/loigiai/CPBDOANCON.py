import sys
def main():
    d=sys.stdin.buffer.read().split();n=int(d[0]);a=list(map(int,d[1:1+n]))+[-1]
    best=[0]*(n+2);st=[]
    for i in range(n+1):
        x=a[i];start=i
        while st and st[-1][1]>=x:
            s,h=st.pop();w=i-s
            if h>best[w]: best[w]=h
            start=s
        st.append((start,x))
    for w in range(n-1,0,-1):
        if best[w+1]>best[w]: best[w]=best[w+1]
    sys.stdout.write(' '.join(map(str,best[1:n+1]))+'\n')
main()
