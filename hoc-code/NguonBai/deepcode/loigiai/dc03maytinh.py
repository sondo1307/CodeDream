a = int(input())
op = input()
b = int(input())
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
