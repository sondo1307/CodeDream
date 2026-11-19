def search_records(titles, keyword):
    keyword = keyword.lower()
    result = []
    for t in titles:
        if keyword in t.lower():
            result.append(t)
    return result
n = int(input())
titles = []
for i in range(n):
    titles.append(input())
keyword = input().strip()
found = search_records(titles, keyword)
if found:
    for t in found:
        print(t)
else:
    print("Khong tim thay")
