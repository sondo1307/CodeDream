import sys
from collections import Counter
def main():
    t=sys.stdin.buffer.read().split(); n=int(t[0])
    c=Counter(int(t[1+2*i])-int(t[2+2*i]) for i in range(n))
    ans=c.get(0,0)*(c.get(0,0)-1)//2
    for k,v in c.items():
        if k>0: ans+=v*c.get(-k,0)
    print(ans)
main()
