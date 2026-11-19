try:
    s = input()
except EOFError:
    s = ""
s = s.lower()
if "xin chao" in s or "hello" in s:
    print("Chao hoi")
elif "game" in s and "python" in s:
    print("Lam game")
elif "game" in s:
    print("Giai tri")
elif "python" in s or "lap trinh" in s:
    print("Lap trinh")
elif "bai tap" in s or "hoc" in s:
    print("Hoc tap")
else:
    print("Khong ro")
