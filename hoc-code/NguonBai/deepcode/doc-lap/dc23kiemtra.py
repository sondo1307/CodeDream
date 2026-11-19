import sys
d = sys.stdin.read().split()
x, y = int(d[0]), int(d[1])
if x == y:
    print("DAT")
else:
    print("CHUA DAT (lech " + str(abs(x - y)) + ")")
