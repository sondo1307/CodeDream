import sys
a = [int(x) for x in sys.stdin.read().split()[:6]]
ten = ["Jan", "Feb", "Mar", "Apr", "May", "Jun"]
m = max(a)
i = a.index(m)
print(ten[i], m)
