che_do = input().strip()
moi = input()
with open("memo.txt", "w", encoding="utf-8") as f:
    f.write("Dong cu\n")
with open("memo.txt", che_do, encoding="utf-8") as f:
    f.write(moi + "\n")
with open("memo.txt", "r", encoding="utf-8") as f:
    for d in f:
        print(d.rstrip("\n"))
