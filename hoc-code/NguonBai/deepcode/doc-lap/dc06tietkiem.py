du = 0
out = []
while True:
    try:
        line = input()
    except EOFError:
        break
    p = line.split()
    if p == ["thoat"]:
        out.append("Tam biet! So du cuoi: " + str(du))
        break
    if p == ["xem"]:
        out.append("So du: " + str(du))
        continue
    if len(p) == 2 and p[0] in ("nap", "rut") and p[1].isdigit():
        x = int(p[1])
        if p[0] == "nap":
            du += x
            out.append("Da nap " + str(x) + ". So du: " + str(du))
        elif x > du:
            out.append("Khong du tien!")
        else:
            du -= x
            out.append("Da rut " + str(x) + ". So du: " + str(du))
        continue
    out.append("Lenh khong hop le")
print("\n".join(out))
