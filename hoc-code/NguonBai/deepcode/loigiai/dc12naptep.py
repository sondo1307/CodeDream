def parse_line(line):
    parts = line.strip().split("|")
    if len(parts) != 4:
        raise ValueError("Sai so truong")
    item = {"id": int(parts[0]), "type": parts[1],
            "description": parts[2], "amount": int(parts[3])}
    if item["type"] not in ["THU", "CHI"]:
        raise ValueError("Sai loai")
    if item["amount"] <= 0:
        raise ValueError("So tien khong duong")
    return item
n = int(input())
transactions = []
bad = 0
for i in range(n):
    line = input()
    try:
        transactions.append(parse_line(line))
    except ValueError:
        bad += 1
tong_thu = 0
tong_chi = 0
for t in transactions:
    if t["type"] == "THU":
        tong_thu += t["amount"]
    else:
        tong_chi += t["amount"]
print("Hop le:", len(transactions))
print("Bo qua:", bad)
print("Tong thu:", tong_thu)
print("Tong chi:", tong_chi)
