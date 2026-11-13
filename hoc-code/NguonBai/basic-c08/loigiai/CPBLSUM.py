import sys
n = int(sys.stdin.read().split()[0])
res = []
cur = []
def go(rem, lo):
    if rem == 0:
        if len(cur) >= 2:
            res.append(" ".join(map(str, cur)))
        return
    for v in range(lo, rem + 1):
        cur.append(v)
        go(rem - v, v)
        cur.pop()
go(n, 1)
sys.stdout.write("\n".join(res) + ("\n" if res else ""))
