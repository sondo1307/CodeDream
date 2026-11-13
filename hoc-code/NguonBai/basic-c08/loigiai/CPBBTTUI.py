import sys
import numpy as np
def gen(items):
    w = np.zeros(1, dtype=np.int64); v = np.zeros(1, dtype=np.int64)
    for a, b in items:
        w = np.concatenate([w, w + a]); v = np.concatenate([v, v + b])
    return w, v
def main():
    d = list(map(int, sys.stdin.buffer.read().split()))
    n, M = d[0], d[1]
    it = [(d[2 + 2 * i], d[3 + 2 * i]) for i in range(n)]
    h = n // 2
    w1, v1 = gen(it[:h]); w2, v2 = gen(it[h:])
    o = np.argsort(w2, kind='stable'); w2 = w2[o]; v2 = np.maximum.accumulate(v2[o])
    m1 = w1 <= M; w1 = w1[m1]; v1 = v1[m1]
    idx = np.searchsorted(w2, M - w1, side='right') - 1
    # idx >= 0 always since w2[0]==0
    print(int((v1 + v2[idx]).max()))
main()
