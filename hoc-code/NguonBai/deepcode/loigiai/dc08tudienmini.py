n = int(input())
vocabulary = {}
for i in range(n):
    word, meaning = input().split("=")
    vocabulary[word] = meaning
m = int(input())
for i in range(m):
    q = input().strip().lower()
    print(vocabulary.get(q, "Khong tim thay"))
