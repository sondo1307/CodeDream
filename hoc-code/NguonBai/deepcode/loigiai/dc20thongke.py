scores = [int(x) for x in input().split()]
print("Cao nhat:", max(scores))
print("Thap nhat:", min(scores))
print(f"Trung binh: {sum(scores) / len(scores):.2f}")
