import sys
import numpy as np
def main():
    d = sys.stdin.buffer.read().split()
    q = int(d[0])
    a = [int(x) for x in d[1:1+q]]
    LIM = 31623
    sieve = bytearray([1])*(LIM+1); sieve[0]=sieve[1]=0
    for i in range(2, int(LIM**0.5)+1):
        if sieve[i]: sieve[i*i::i] = bytearray(len(range(i*i, LIM+1, i)))
    primes = [i for i in range(LIM+1) if sieve[i]]
    rem = np.array(a, dtype=np.int64)
    sig = [1]*q
    for p in primes:
        if p*p > int(rem.max()): break
        idx = np.nonzero(rem % p == 0)[0]
        for i in idx.tolist():
            x = int(rem[i]); s = 1; pw = 1
            while x % p == 0:
                x //= p; pw *= p; s += pw
            rem[i] = x; sig[i] *= s
    remL = rem.tolist()
    for i in range(q):
        if remL[i] > 1: sig[i] *= remL[i] + 1
    print(" ".join(map(str, sig)))
main()
