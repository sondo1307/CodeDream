import sys
data = sys.stdin.read().split()
n = int(data[0])
a = list(map(int, data[1:1 + n]))
d = [a[i + 1] - a[i] for i in range(n - 1)]
print(" ".join(map(str, d)))
if all(x > 0 for x in d):
    print("TANG LIEN TUC")
elif all(x < 0 for x in d):
    print("GIAM LIEN TUC")
elif a[-1] > a[0]:
    print("TANG")
elif a[-1] < a[0]:
    print("GIAM")
else:
    print("ON DINH")
