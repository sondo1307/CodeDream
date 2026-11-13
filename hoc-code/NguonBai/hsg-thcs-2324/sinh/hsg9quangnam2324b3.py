import random,json,string
random.seed(318);T=[]
def word(L): return "".join(random.choice(string.ascii_lowercase+string.digits) for _ in range(L))
T+=["abc\n","123\n","a1b2c3 d4e5\n","   hello   world  9\n","x\n","0 0 0 abc 0\n","Viet Nam 1945 HoChiMinh\n","9999999999\n"]
for _ in range(4): T.append("  ".join(word(random.randint(1,10)) for _ in range(random.randint(1,30)))+"\n")
s=" ".join(word(random.randint(1,12)) for _ in range(40));T.append(s[:255].strip()+"\n")
parts=[];L=0
while L<295000:
    w=word(random.randint(1,15));parts.append(w);L+=len(w)+1
T.append(" ".join(parts)+"\n")
T.append(("9"*1000+" ")*280+"ab\n")
print(json.dumps(T))
