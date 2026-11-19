a = int(input())
b = int(input())
try:
    print(f"{a / b:.2f}")
except ZeroDivisionError:
    print("Khong the chia cho 0")
