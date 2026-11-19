def classify(score):
    if score >= 8:
        return "Gioi"
    elif score >= 6.5:
        return "Kha"
    elif score >= 5:
        return "TB"
    else:
        return "Yeu"
n = int(input())
passed = 0
for k in range(1, n + 1):
    parts = input().split()
    actual = classify(float(parts[0]))
    if actual == parts[1]:
        passed += 1
        print(f"Test {k}: DAT")
    else:
        print(f"Test {k}: SAI (nhan duoc {actual})")
print(f"Tong: {passed}/{n} test dat")
