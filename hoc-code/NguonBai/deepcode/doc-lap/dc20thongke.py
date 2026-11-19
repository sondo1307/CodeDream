a = list(map(int, input().split()))
print(f"Cao nhat: {max(a)}")
print(f"Thap nhat: {min(a)}")
print(f"Trung binh: {sum(a) / len(a):.2f}")
