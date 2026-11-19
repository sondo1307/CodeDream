days = {"mon": "Thu hai", "tue": "Thu ba", "wed": "Thu tu", "thu": "Thu nam",
        "fri": "Thu sau", "sat": "Thu bay", "sun": "Chu nhat"}
key = input().strip().lower()
print(days.get(key, "Khong hop le"))
