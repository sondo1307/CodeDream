import random,json,string
random.seed(322);T=[]
def t(words):
    s="".join(random.choice("12")+w if not isinstance(w,tuple) else w[0]+w[1] for w in words)
    T.append(f"{len(s)}\n{s}\n")
def W(L): return "".join(random.choice(string.ascii_lowercase) for _ in range(L))
t([("1","a")]);t([("2","a")]);t([("2","abc")]);t([("1","xin"),("2","oahc")]);t([("2","ab"),("2","ab"),("2","ab")])
for _ in range(5): t([W(random.randint(1,10)) for _ in range(random.randint(1,30))])
ws=[];L=0
while L<99000: w=W(random.randint(1,12));ws.append(w);L+=len(w)+1
t(ws)
ws=[W(1) for _ in range(50000)];t(ws)
t([("2",W(99999))]);t([("1",W(5000)),("2",W(5000))]);t([("1","z")]*30)
print(json.dumps(T))
