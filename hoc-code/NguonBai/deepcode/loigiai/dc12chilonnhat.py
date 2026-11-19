n = int(input())
transactions = []
for i in range(n):
    parts = input().strip().split("|")
    transactions.append({"type": parts[1], "description": parts[2], "amount":
int(parts[3])})
best = None
for t in transactions:
    if t["type"] == "CHI":
        if best is None or t["amount"] > best["amount"]:
            best = t
if best is None:
    print("Khong co khoan chi")
else:
    print("Chi lon nhat:", best["description"], "-", best["amount"])
