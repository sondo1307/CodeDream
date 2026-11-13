import sys,random,string
i=int(sys.argv[1]);random.seed(23000+i)
fix=["DiemTbHk1","lop9A10","a","A","abc","Abc","x1Y2Z3","DiemTrungBinhHocKy1Lop9A"]
if i<len(fix): s=fix[i]
else:
    k=random.randint(2,8) if i<14 else 30
    ws=[]
    for j in range(k):
        L=random.randint(1,8)
        w=''.join(random.choice(string.ascii_lowercase+string.digits*(j>0 or True)) for _ in range(L))
        w=random.choice(string.ascii_lowercase)+w[1:]
        ws.append(w)
    s=(ws[0].capitalize() if random.random()<.5 else ws[0])+''.join(w.capitalize() for w in ws[1:])
print(s)
