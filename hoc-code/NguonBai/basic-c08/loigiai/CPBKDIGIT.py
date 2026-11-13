from math import comb
n, k = map(int, input().split())
if k == 0:
    print(0)
else:
    res = 0; ones = 0
    bits = bin(n)[2:]; L = len(bits)
    for i, c in enumerate(bits):
        if c == '1':
            rem = L - i - 1
            need = k - ones
            if 0 <= need <= rem: res += comb(rem, need)
            ones += 1
    if ones == k: res += 1
    print(res)
