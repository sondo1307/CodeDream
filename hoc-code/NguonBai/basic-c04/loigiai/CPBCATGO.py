import sys, heapq
def main():
    d = sys.stdin.buffer.read().split()
    n = int(d[0]); h = list(map(int, d[1:1+n])); heapq.heapify(h); c = 0
    while len(h) > 1:
        a = heapq.heappop(h); b = heapq.heappop(h); c += a+b; heapq.heappush(h, a+b)
    print(c)
main()
