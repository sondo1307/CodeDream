import sys
import numpy as np
def main():
    L, R = map(int, sys.stdin.read().split()[:2])
    PR = [2,3,5,7,11,13,17,19,23,29,31,37,41,43,47,53,59,61,67,71,73,79,83,89,97,101,103,107,109,113]
    isp = np.zeros(200, dtype=bool)
    isp[PR] = True
    total = 0
    KHUC = 1_000_000   # xử lý từng khúc để tiết kiệm bộ nhớ
    for ln in range(len(str(L)), len(str(R)) + 1):
        h = (ln + 1) // 2
        for dau in range(10 ** (h - 1), 10 ** h, KHUC):
            half = np.arange(dau, min(dau + KHUC, 10 ** h), dtype=np.int64)
            x = half.copy()
            s = np.zeros_like(half)
            val = half.copy()
            cuoi = x % 10                      # chữ số cuối của nửa đầu
            for i in range(h):
                d = x % 10; x //= 10
                s += d
                if ln % 2 == 0 or i > 0:       # độ dài lẻ: chữ số giữa không lặp lại
                    val = val * 10 + d
            ds = 2 * s - (cuoi if ln % 2 == 1 else 0)
            total += int(((val >= L) & (val <= R) & isp[ds]).sum())
    print(total)
main()
