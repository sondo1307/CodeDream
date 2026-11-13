import sys
def main():
    n, k = map(int, sys.stdin.read().split()[:2])
    N = 2700000
    s = bytearray([1]) * (N + 1); s[0] = s[1] = 0
    for i in range(2, int(N ** 0.5) + 1):
        if s[i]: s[i*i::i] = bytearray(len(range(i*i, N + 1, i)))
    pr = [i for i in range(N + 1) if s[i]]
    best = -1
    i = 0
    while i + k <= len(pr):
        v = 1
        for j in range(i, i + k): v *= pr[j]
        if v > n: break
        best = v
        i += 1
    print(best)
main()
