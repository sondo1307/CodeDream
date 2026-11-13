import sys, heapq
def main():
    d = sys.stdin.buffer.read().split()
    k, n, m = int(d[0]), int(d[1]), int(d[2])
    A = [-int(x) for x in d[3:3+n]]; Bh = [-int(x) for x in d[3+n:3+n+m]]
    heapq.heapify(A); heapq.heapify(Bh)
    pop = heapq.heappop; push = heapq.heappush
    while A and Bh:
        c = min(k, len(A), len(Bh))
        ta = [-pop(A) for _ in range(c)]; tb = [-pop(Bh) for _ in range(c)]
        for x, y in zip(ta, tb):
            if x > y: push(A, -(x-y))
            elif y > x: push(Bh, -(y-x))
    if not A and not Bh: print("An and Binh draw"); return
    name, h = ("An", A) if A else ("Binh", Bh)
    print(name + " wins"); print(" ".join(str(-x) for x in sorted(h)))
main()
