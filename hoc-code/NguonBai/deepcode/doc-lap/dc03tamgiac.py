a = int(input().strip())
b = int(input().strip())
c = int(input().strip())
if a <= 0 or b <= 0 or c <= 0 or a + b <= c or a + c <= b or b + c <= a:
    print("Khong phai tam giac")
elif a == b == c:
    print("Tam giac deu")
elif a == b or b == c or a == c:
    print("Tam giac can")
elif a*a == b*b + c*c or b*b == a*a + c*c or c*c == a*a + b*b:
    print("Tam giac vuong")
else:
    print("Tam giac thuong")
