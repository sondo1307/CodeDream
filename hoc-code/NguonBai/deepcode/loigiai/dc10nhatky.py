n = int(input())
with open("nhatky.txt", "w", encoding="utf-8") as f:
    for i in range(n):
        f.write(input() + "\n")
stt = 0
with open("nhatky.txt", "r", encoding="utf-8") as f:
    for line in f:
        stt += 1
        print(f"{stt}. {line.strip()}")
