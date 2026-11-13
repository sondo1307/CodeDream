import sys
s = sorted(sys.stdin.read().split()[0])
n = len(s); res = ["".join(s)]
while True:
    i = n - 2
    while i >= 0 and s[i] >= s[i + 1]: i -= 1
    if i < 0: break
    j = n - 1
    while s[j] <= s[i]: j -= 1
    s[i], s[j] = s[j], s[i]
    s[i + 1:] = s[i + 1:][::-1]
    res.append("".join(s))
sys.stdout.write("\n".join(res) + "\n")
