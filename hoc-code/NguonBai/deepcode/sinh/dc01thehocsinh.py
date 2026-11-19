import json
# 3 dòng: tên, lớp, môn học yêu thích (không dấu như ví dụ).
bo = [
    ("An", "6A2", "Toan"), ("Minh", "7B", "Tieng Anh"), ("Hoa", "5A", "Ve"),
    ("Nguyen Van Nam", "8C3", "Lich su"), ("Mai", "6A1", "Am nhac"),
    ("Tuan", "9A", "Vat ly"), ("Ngoc Anh", "4B", "Khoa hoc"),
    ("Bao", "6D", "Tin hoc"), ("Linh", "7A5", "The duc"),
    ("Tran Thi Thu Ha", "8A", "Ngu van"), ("Khoa", "6E", "Lap trinh Python"),
    ("Y", "1A", "Toan"), ("Duc Huy", "5C", "Mi thuat"),
    ("Phuong", "6A10", "Cong nghe"), ("Le Hoang Minh Khang", "7C", "Dia ly"),
    ("Robo", "9D", "Tin hoc va Toan"),
]
print(json.dumps(["\n".join(t) + "\n" for t in bo]))
