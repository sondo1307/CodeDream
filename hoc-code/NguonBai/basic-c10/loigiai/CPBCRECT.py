import sys
def main():
    d=sys.stdin.buffer.read().split();m=int(d[0]);n=int(d[1])
    p=2;h=[0]*n;tot=0
    for _ in range(m):
        r=[]
        while len(r)<n:
            r.extend(c-48 for c in d[p]);p+=1
        for j in range(n): h[j]=h[j]+1 if r[j] else 0
        st=[];cnt=[0]*n
        for j in range(n):
            x=h[j]
            while st and h[st[-1]]>=x: st.pop()
            if st:
                pj=st[-1];c=cnt[pj]+x*(j-pj)
            else: c=x*(j+1)
            cnt[j]=c;tot+=c;st.append(j)
    print(tot)
main()
