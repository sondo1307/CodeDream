import sys
def main():
    d = sys.stdin.read().split()
    s = d[0]; m = int(d[1])
    from collections import Counter
    cnt = Counter({0: 1})
    for ch in s:
        v = ord(ch) - 48
        nc = Counter()
        for k, c in cnt.items():
            nc[k] += c
            nc[k + v] += c
            nc[k - v] += c
        cnt = nc
    print(cnt.get(m, 0))
main()
