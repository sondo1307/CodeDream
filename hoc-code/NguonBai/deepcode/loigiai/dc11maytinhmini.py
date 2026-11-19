def tinh(dong):
    phan = dong.split()
    if len(phan) != 3:
        return "Loi: sai dinh dang"
    try:
        a = int(phan[0])
        b = int(phan[2])
    except ValueError:
        return "Loi: so khong hop le"
    op = phan[1]
    try:
        if op == "+":
            return a + b
        elif op == "-":
            return a - b
        elif op == "*":
            return a * b
        elif op == "/":
            return f"{a / b:.2f}"
        elif op == "//":
            return a // b
        elif op == "%":
            return a % b
        else:
            return "Loi: phep tinh khong ho tro"
    except ZeroDivisionError:
        return "Loi: chia cho 0"
n = int(input())
for i in range(n):
    print(tinh(input()))
