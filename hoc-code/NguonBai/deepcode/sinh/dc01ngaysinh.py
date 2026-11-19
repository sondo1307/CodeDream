import json, datetime
# Ngày, tháng (2 chữ số), năm (4 chữ số); mọi ngày đều hợp lệ.
ngay = [
    (1, 1, 2013), (31, 12, 2015), (29, 2, 2012), (28, 2, 2014),
    (15, 6, 2013), (9, 9, 2009), (10, 10, 2010), (30, 4, 2016),
    (2, 9, 2014), (20, 11, 2012), (1, 6, 2011), (31, 1, 2015),
    (14, 3, 2013), (7, 8, 2016), (25, 12, 2010), (31, 10, 2014),
    (12, 5, 2012),
]
out = []
for d, m, y in ngay:
    datetime.date(y, m, d)  # kiểm tra hợp lệ
    out.append(f"{d:02d}\n{m:02d}\n{y}\n")
print(json.dumps(out))
