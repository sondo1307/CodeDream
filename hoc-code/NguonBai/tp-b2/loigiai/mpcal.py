import sys
t = sys.stdin.read().split()
a = float(t[0]); b = float(t[1]); c = t[2]
if c == "+":
    r = a + b
elif c == "-":
    r = a - b
elif c == "*":
    r = a * b
else:
    r = a / b
print("%.2f" % (r + 0.0))
