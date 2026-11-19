n = int(input())
v = [int(x) for x in input().split()]
ch = [v[i] - v[i - 1] for i in range(1, n)]
print(" ".join([str(c) for c in ch]))
up = len([c for c in ch if c > 0])
down = len([c for c in ch if c < 0])
if up == len(ch):
    print("TANG LIEN TUC")
elif down == len(ch):
    print("GIAM LIEN TUC")
elif v[-1] > v[0]:
    print("TANG")
elif v[-1] < v[0]:
    print("GIAM")
else:
    print("ON DINH")
