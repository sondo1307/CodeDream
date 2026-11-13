import sys
def main():
    d = sys.stdin.buffer.read().split()
    n = int(d[0]); seen = set()
    for v in map(int, d[1:1+n]):
        while v % 2 == 0 and v not in seen:
            seen.add(v); v //= 2
    print(len(seen))
main()
