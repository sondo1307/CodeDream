ten = {"mon": "Thu hai", "tue": "Thu ba", "wed": "Thu tu", "thu": "Thu nam",
       "fri": "Thu sau", "sat": "Thu bay", "sun": "Chu nhat"}
try:
    s = input()
except EOFError:
    s = ""
k = s.strip().lower()
print(ten.get(k, "Khong hop le"))
