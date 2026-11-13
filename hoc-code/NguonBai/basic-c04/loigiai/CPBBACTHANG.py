import sys, heapq
def main():
    d = sys.stdin.buffer.read().split()
    n = int(d[0]); a = d[1:1+n]
    h = []; s = 0; removed = bytearray(n)
    push = heapq.heappush; pop = heapq.heappop
    for i in range(n):
        v = int(a[i]); s += v
        if v < 0:
            push(h, (v, i))
            if s < 0:
                u, j = pop(h); s -= u; removed[j] = 1
    res = [str(i+1) for i in range(n) if not removed[i]]
    sys.stdout.write(str(len(res)) + "\n" + " ".join(res) + "\n")
main()
