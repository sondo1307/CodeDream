import sys
def main():
    d=sys.stdin.buffer.read().split();n=int(d[0]);q=int(d[1]);h=list(map(int,d[2:2+n]))
    dp=[0]*n;st=[]
    for i in range(n-1,-1,-1):
        x=h[i]
        while st and h[st[-1]]<=x: st.pop()
        dp[i]=dp[st[-1]]+1 if st else 0
        st.append(i)
    sys.stdout.write('\n'.join(str(dp[int(t)-1]) for t in d[2+n:2+n+q])+'\n')
main()
