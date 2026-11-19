required = ["TEN", "VAN DE", "NGUOI DUNG", "MUC TIEU", "PHAM VI", "KIEM THU"]
n = int(input())
have = []
for i in range(n):
    key, value = input().split(":")
    if value.strip() != "":
        have.append(key.strip())
missing = []
for item in required:
    if item not in have:
        missing.append(item)
if len(missing) == 0:
    print("DAC TA DAY DU")
else:
    print("Thieu", len(missing), "muc:")
    for item in missing:
        print("-", item)
