try:
    s = input()
except EOFError:
    s = ""
d = {"ko": "khong", "dc": "duoc", "j": "gi", "bn": "ban"}
print(" ".join(d.get(w, w) for w in s.lower().split()))
