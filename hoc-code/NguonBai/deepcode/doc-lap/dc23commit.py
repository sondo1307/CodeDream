try:
    s = input()
except EOFError:
    s = ""
s = s.strip()
if s.lower() in ("update", "sua", "fix", "test"):
    print("VO NGHIA")
elif len(s) < 10:
    print("QUA NGAN")
elif len(s) > 50:
    print("QUA DAI")
elif not (s[0].isalpha() and s[0].isupper()):
    print("CHUA VIET HOA")
else:
    print("TOT")
