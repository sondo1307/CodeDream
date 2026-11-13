import sys
import numpy as np
def main():
    d=sys.stdin.buffer.read().split();n=int(d[0])
    x=np.array(d[1:1+n],dtype=np.float64);v=np.array(d[1+n:1+2*n],dtype=np.float64)
    lo,hi=0.0,2e9
    for _ in range(100):
        mid=(lo+hi)/2
        if (x-v*mid).max()<=(x+v*mid).min(): hi=mid
        else: lo=mid
    print("%.12f"%hi)
main()
