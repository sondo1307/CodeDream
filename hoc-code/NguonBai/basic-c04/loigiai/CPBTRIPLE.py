import sys
from collections import Counter
def main():
    t=sys.stdin.buffer.read().split(); n=int(t[0]); X=int(t[1])
    a=list(map(int,t[2:2+n]))
    R=Counter(a); L=Counter(); ans=0
    for v in a:
        R[v]-=1
        if v%X==0:
            ans+=L.get(v//X,0)*R.get(v*X,0)
        L[v]+=1
    print(ans)
main()
