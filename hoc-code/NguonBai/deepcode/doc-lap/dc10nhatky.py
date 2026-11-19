n = int(input())
dong = [input() for _ in range(n)]
with open("nhatky.txt", "w", encoding="utf-8") as f:
    for d in dong:
        f.write(d + "\n")
with open("nhatky.txt", "r", encoding="utf-8") as f:
    doc = [x.rstrip("\n") for x in f]
for i, d in enumerate(doc, 1):
    print(f"{i}. {d}")
