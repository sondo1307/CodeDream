import sys
n = int(sys.stdin.read().split()[0])
res = []
def go(s, last):
    if len(s) == n:
        res.append(s); return
    go(s + 'A', 'A')
    if last != 'B':
        go(s + 'B', 'B')
go('', '')
sys.stdout.write("\n".join(res) + "\n")
