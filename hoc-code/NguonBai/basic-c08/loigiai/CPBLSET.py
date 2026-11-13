import sys
n = int(sys.stdin.read().split()[0])
res = []
cur = []
def go(start):
    for i in range(start, n + 1):
        cur.append(str(i))
        res.append(" ".join(cur))
        go(i + 1)
        cur.pop()
go(1)
sys.stdout.write("\n".join(res) + "\n")
