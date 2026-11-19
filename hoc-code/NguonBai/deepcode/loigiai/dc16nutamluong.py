level = 5
                   # luu am luong theo don vi 0.1 de tranh sai so so thuc
for key in input().split():
    if key == "+":
        level = min(10, level + 1)
    elif key == "-":
        level = max(0, level - 1)
print(f"{level / 10:.1f}")
