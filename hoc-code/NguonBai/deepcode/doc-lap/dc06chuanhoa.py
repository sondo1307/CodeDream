try:
    s = input()
except EOFError:
    s = ""
print(s.strip().lower())
