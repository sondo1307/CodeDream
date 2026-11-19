msg = input().strip()
if msg.lower() in ["update", "sua", "fix", "test"]:
    print("VO NGHIA")
elif len(msg) < 10:
    print("QUA NGAN")
elif len(msg) > 50:
    print("QUA DAI")
elif not msg[0].isupper():
    print("CHUA VIET HOA")
else:
    print("TOT")
