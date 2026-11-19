mode = input().strip()
text = input()
with open("memo.txt", "w", encoding="utf-8") as f:
    f.write("Dong cu\n")
with open("memo.txt", mode, encoding="utf-8") as f:
    f.write(text + "\n")
with open("memo.txt", "r", encoding="utf-8") as f:
    print(f.read(), end="")
