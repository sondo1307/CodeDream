try:
    s = input()
except EOFError:
    s = ""
n = len(s.split())
print(n)
print("Dat" if n >= 5 else "Chua dat")
