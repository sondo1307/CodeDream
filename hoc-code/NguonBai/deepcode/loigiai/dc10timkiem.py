n = int(input())
with open("server_log.txt", "w", encoding="utf-8") as f:
    for i in range(n):
        f.write(input() + "\n")
keyword = input().strip().lower()
found = 0
stt = 0
with open("server_log.txt", "r", encoding="utf-8") as f:
    for line in f:
        stt += 1
        line = line.strip()
        if keyword in line.lower():
            found += 1
            print(f"Dong {stt}: {line}")
if found == 0:
    print("Khong tim thay")
else:
    print("Tim thay", found, "dong")
