import sys
s = sys.stdin.buffer.read().decode()
key = sum(ord(c) - 48 for c in s if '0' <= c <= '9')
words = []
for w in s.split():
    w2 = "".join(c for c in w if not ('0' <= c <= '9'))
    if w2: words.append(w2[::-1])
print(" ".join([str(key)] + words))
