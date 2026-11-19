a = int(input())
b = int(input())
c = int(input())
if a <= 0 or b <= 0 or c <= 0 or a + b <= c or a + c <= b or b + c <= a:
    print("Khong phai tam giac")
elif a == b == c:
    print("Tam giac deu")
elif a == b or b == c or a == c:
    print("Tam giac can")
elif a * a + b * b == c * c or a * a + c * c == b * b or b * b + c * c == a * a:
    print("Tam giac vuong")
else:
    print("Tam giac thuong")
