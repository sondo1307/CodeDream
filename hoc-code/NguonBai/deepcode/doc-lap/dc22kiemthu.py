def classify(score):
    if score >= 8:
        return "Gioi"
    if score >= 6.5:
        return "Kha"
    if score >= 5:
        return "TB"
    return "Yeu"

n = int(input())
ok = 0
out = []
for k in range(1, n + 1):
    parts = input().split()
    score = float(parts[0])
    expected = parts[1] if len(parts) > 1 else ""
    got = classify(score)
    if got == expected:
        ok += 1
        out.append(f"Test {k}: DAT")
    else:
        out.append(f"Test {k}: SAI (nhan duoc {got})")
out.append(f"Tong: {ok}/{n} test dat")
print("\n".join(out))
