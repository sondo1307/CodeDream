cau = 0
hoi = 0
while True:
    try:
        s = input()
    except EOFError:
        break
    t = s.strip()
    if t.lower() == "bye":
        break
    cau += 1
    if t.endswith("?"):
        hoi += 1
print("So cau: " + str(cau))
print("So cau hoi: " + str(hoi))
