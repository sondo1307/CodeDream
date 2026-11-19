import sys
data = sys.stdin.read().split()
n = int(data[0])
tu = data[1:1 + n]
nhom = {}
for w in set(tu):
    nhom.setdefault(w[0], []).append(w)
for c in sorted(nhom):
    print(c + ": " + " ".join(sorted(nhom[c])))
