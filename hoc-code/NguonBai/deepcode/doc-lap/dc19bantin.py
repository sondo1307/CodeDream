import sys
d = sys.stdin.read().split()
n = int(d[0])
p = 1
t1 = d[p]; p += 1
a = [int(x) for x in d[p:p + n]]; p += n
t2 = d[p]; p += 1
b = [int(x) for x in d[p:p + n]]
for t, x in ((t1, a), (t2, b)):
    print(f"{t}: max={max(x)}, min={min(x)}, tb={sum(x) / n:.1f}")
sa, sb = sum(a), sum(b)
if sa > sb:
    print(f"Nong hon trung binh: {t1}")
elif sb > sa:
    print(f"Nong hon trung binh: {t2}")
else:
    print("Nong hon trung binh: bang nhau")
k = sum(1 for i in range(n) if a[i] > b[i])
print(f"So thang {t1} nong hon {t2}: {k}")
