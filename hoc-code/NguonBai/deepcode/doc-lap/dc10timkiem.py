n = int(input())
dong = [input() for _ in range(n)]
tu = input()
with open("server_log.txt", "w", encoding="utf-8") as f:
    for d in dong:
        f.write(d + "\n")
with open("server_log.txt", "r", encoding="utf-8") as f:
    doc = [x.rstrip("\n") for x in f]
k = 0
tu_t = tu.lower()
for i, d in enumerate(doc, 1):
    if tu_t in d.lower():
        print(f"Dong {i}: {d}")
        k += 1
if k == 0:
    print("Khong tim thay")
else:
    print(f"Tim thay {k} dong")
