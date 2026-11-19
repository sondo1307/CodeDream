s = input().strip().lstrip('+')
print(sum(int(c) for c in s if c.isdigit()))
