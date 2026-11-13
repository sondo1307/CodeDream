import sys
import numpy as np
def main():
    t=sys.stdin.buffer.read().split(); n=int(t[0])
    a=np.unique(np.array(list(map(int,t[1:n+1])),dtype=np.int64))
    m=len(a)
    for i in range(m-2):
        q=2*a[i+1:]-a[i]
        p=np.searchsorted(a,q)
        p[p>=m]=m-1
        ok=np.nonzero(a[p]==q)[0]
        if len(ok):
            j=i+1+ok[0]
            print(a[i],a[j],2*a[j]-a[i]); return
    print("0 0 0")
main()
