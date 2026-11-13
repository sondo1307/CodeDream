import sys, heapq
def main():
    d = sys.stdin.buffer.read().split()
    n = int(d[0]); lo = []; hi = []; out = []
    push = heapq.heappush; pop = heapq.heappop
    for i in range(1, n+1):
        v = int(d[i])
        if lo and v > -lo[0]: push(hi, v)
        else: push(lo, -v)
        if len(lo) > len(hi)+1: push(hi, -pop(lo))
        elif len(hi) > len(lo): push(lo, -pop(hi))
        if len(lo) > len(hi): out.append("%d.0" % (-lo[0]))
        else:
            s = -lo[0] + hi[0]
            out.append("%d.%d" % (s//2, 5 if s % 2 else 0))
    sys.stdout.write("\n".join(out) + "\n")
main()
