import sys
from collections import Counter
def main():
    t=sys.stdin.buffer.read().split(); n=int(t[0])
    c=Counter()
    for i in range(n):
        f=t[1+2*i][:2]; s=t[2+2*i]
        if f!=s: c[(f,s)]+=1
    ans=0
    for (f,s),v in c.items(): ans+=v*c.get((s,f),0)
    print(ans//2)
main()
