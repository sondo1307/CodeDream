import sys, heapq
def main():
    d = sys.stdin.buffer.read().split()
    n = int(d[0]); T = int(d[1])
    h = []; s = 0; best = 0
    for i in range(n):
        x = int(d[2+2*i]); a = int(d[3+2*i])
        if x > T: break
        heapq.heappush(h, -a); s += a
        while h and x + s > T:
            s += heapq.heappop(h)
        if len(h) > best: best = len(h)
    print(best)
main()
