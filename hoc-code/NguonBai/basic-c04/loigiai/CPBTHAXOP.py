import sys, heapq
def main():
    d = sys.stdin.buffer.read().split()
    n = int(d[0]); w = list(map(int, d[1:1+n]))
    h = []; inc = 0
    for i, x in enumerate(w):
        if h:
            m = heapq.heappop(h); inc += m; heapq.heappush(h, 2*m)
        heapq.heappush(h, x)
    print(inc)
main()
