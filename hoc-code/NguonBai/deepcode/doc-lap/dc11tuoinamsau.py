try:
    s = input()
except EOFError:
    s = ""
try:
    t = int(s)
    print("Nam sau ban " + str(t + 1) + " tuoi")
except ValueError:
    print("Du lieu khong hop le")
