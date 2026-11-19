n = int(input())
out = []
for _ in range(n):
    try:
        line = input()
    except EOFError:
        line = ""
    p = line.split()
    if len(p) != 3:
        out.append("Loi: sai dinh dang")
        continue
    sa, op, sb = p
    try:
        a = int(sa)
        b = int(sb)
    except ValueError:
        out.append("Loi: so khong hop le")
        continue
    if op not in ("+", "-", "*", "/", "//", "%"):
        out.append("Loi: phep tinh khong ho tro")
        continue
    if op in ("/", "//", "%") and b == 0:
        out.append("Loi: chia cho 0")
        continue
    if op == "+":
        out.append(str(a + b))
    elif op == "-":
        out.append(str(a - b))
    elif op == "*":
        out.append(str(a * b))
    elif op == "/":
        out.append(f"{a / b:.2f}")
    elif op == "//":
        out.append(str(a // b))
    else:
        out.append(str(a % b))
print("\n".join(out))
