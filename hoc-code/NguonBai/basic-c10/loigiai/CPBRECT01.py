import sys
def rows(d,m,n):
    p=2;out=[]
    for _ in range(m):
        r=[];
        while len(r)<n:
            t=d[p];p+=1
            r.extend(c-48 for c in t)
        out.append(r)
    return out
def main():
    d=sys.stdin.buffer.read().split();m=int(d[0]);n=int(d[1]);g=rows(d,m,n)
    h=[0]*(n+1);best=0
    for r in g:
        for j in range(n):
            h[j]=h[j]+1 if r[j] else 0
        st=[]
        for i in range(n+1):
            x=h[i];start=i
            while st and st[-1][1]>=x:
                s,hh=st.pop();v=hh*(i-s)
                if v>best: best=v
                start=s
            st.append((start,x))
    print(best)
main()
