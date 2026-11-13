import sys
def main():
    d=sys.stdin.buffer.read().split(); n=int(d[0])
    b=sorted(map(int,d[1:1+n]),reverse=True)
    # others: j<i get j+1 points, j>i get j points (0-based)
    pre=[-1]*(n+1)
    for j in range(n): pre[j+1]=max(pre[j],b[j]+j+1)
    suf=[-1]*(n+1)
    for j in range(n-1,-1,-1): suf[j]=max(suf[j+1],b[j]+j)
    c=0
    for i in range(n):
        if b[i]+n>=max(pre[i],suf[i+1]): c+=1
    print(c)
main()
