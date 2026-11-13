import sys
from collections import deque
def main():
    t=sys.stdin.buffer.read().split(); n=int(t[0])
    a=deque(sorted(map(int,t[1:1+n]))); q=deque(); S=0
    def pop():
        if q and (not a or q[0]<a[0]): return q.popleft()
        return a.popleft()
    for _ in range(n-1):
        x=pop()+pop(); S+=x; q.append(x)
    print("%d.%02d"%(S//20,(S%20)*5))
main()
