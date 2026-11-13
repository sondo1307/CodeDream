import sys, heapq
def main():
    d = sys.stdin.buffer.read().split()
    n = int(d[0]); p = 1
    mx = []; mn = []; dead = bytearray(0); idx = 0; tot = 0
    push = heapq.heappush; pop = heapq.heappop
    dl = []
    for _ in range(n):
        c = int(d[p]); p += 1
        for j in range(c):
            v = int(d[p+j])
            push(mx, (-v, idx)); push(mn, (v, -idx)); dl.append(0); idx += 1
        p += c
        while dl[mx[0][1]]: pop(mx)
        nv, i1 = pop(mx); dl[i1] = 1
        while dl[-mn[0][1]]: pop(mn)
        v2, i2 = pop(mn); dl[-i2] = 1
        tot += -nv - v2
    print(tot)
main()
