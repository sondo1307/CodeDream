import sys
from collections import deque
def main():
    t=sys.stdin.buffer.read().split(); n=int(t[0]); K=int(t[1])
    a=sorted(map(int,t[2:2+n])); q=deque(); i=0; c=0; rem=n
    def pop():
        nonlocal i
        if q and (i>=n or q[0]<a[i]): return q.popleft()
        i+=1; return a[i-1]
    def top():
        if q and (i>=n or q[0]<a[i]): return q[0]
        return a[i]
    while top()<K:
        if rem<2: print(-1); return
        x=pop(); y=pop(); q.append(x+2*y); rem-=1; c+=1
    print(c)
main()
