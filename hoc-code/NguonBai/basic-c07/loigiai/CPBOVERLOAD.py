import sys
def main():
    d=sys.stdin.buffer.read().split();n=int(d[0]);m=int(d[1])
    a=list(map(int,d[2:2+n]));b=list(map(int,d[2+n:2+n+m]))
    res=[-1]*n;st=[];i=0
    for j in range(m):
        while i<n and a[i]<=b[j]:
            st.append(i);i+=1
        if st: res[st.pop()]=j+1
    sys.stdout.write("\n".join(map(str,res))+"\n")
main()
