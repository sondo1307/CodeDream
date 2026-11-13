import sys
from collections import defaultdict
def main():
    t=sys.stdin.buffer.read().split(); n=int(t[0])
    cnt=defaultdict(int); ans=0
    for x in t[1:n+1]:
        if x.endswith(b'0'):
            cnt[x]+=1; continue
        ans+=cnt.get(x[::-1],0)
        cnt[x]+=1
    print(ans)
main()
