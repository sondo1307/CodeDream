cau = input().lower()
ket_qua = ""
for tu in cau.split():
    if tu == "ko":
        tu = "khong"
    elif tu == "dc":
        tu = "duoc"
    elif tu == "j":
        tu = "gi"
    elif tu == "bn":
        tu = "ban"
    if ket_qua == "":
        ket_qua = tu
    else:
        ket_qua = ket_qua + " " + tu
print(ket_qua)
