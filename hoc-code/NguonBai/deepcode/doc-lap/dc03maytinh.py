a = int(input().strip())
op = input().strip()
b = int(input().strip())
if op == "+":
    print(a + b)
elif op == "-":
    print(a - b)
elif op == "*":
    print(a * b)
elif op == "/":
    if b == 0:
        print("Khong the chia cho 0")
    else:
        print(a / b)
else:
    print("Phep toan khong hop le")
