import sys
s = sys.stdin.read()
cnt = {}
for ch in s:
    if ch.isalpha():
        ch = ch.upper()
        cnt[ch] = cnt.get(ch, 0) + 1
print(*[cnt.get(c, 0) for c in "MATHPYON"])
def tao(tu):
    k = min(cnt.get(c, 0) // tu.count(c) for c in set(tu))
    for c in tu:
        cnt[c] = cnt.get(c, 0) - k
    return k
print(tao("MATH"))
print(tao("PYTHON"))
