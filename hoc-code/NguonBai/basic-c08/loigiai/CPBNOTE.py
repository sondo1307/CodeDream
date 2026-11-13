import sys
d = sys.stdin.buffer.read().split()
out = []
for i in range(0, len(d) - 1, 2):
    f = int(d[i]); p = int(d[i + 1])
    if f == 0 and p == 0:
        break
    flip = False
    # S_f = revcomp(S_{f-1}) + 'D' + S_{f-1}
    while True:
        mid = 1 << (f - 1)
        if p == mid:
            c = 'D'; break
        if p > mid:
            p -= mid
        else:
            p = mid - p
            flip = not flip
        f -= 1
    if flip:
        c = 'U'
    out.append(c)
sys.stdout.write("\n".join(out) + ("\n" if out else ""))
