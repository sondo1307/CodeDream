import sys,random,string
i=int(sys.argv[1]);random.seed(20000+i)
al=string.ascii_letters+string.digits
def wd(L): return ''.join(random.choice(al) for _ in range(L))
fix=["a","Khanh Hoa que huong toi","abc def ghi","  hello   world  ","Z",wd(255),"x "*127+"y"]
if i<len(fix): s=fix[i]
else:
    parts=[]
    while True:
        p=' '*random.randint(0 if parts else 0,3)+wd(random.randint(1,12))
        if len(''.join(parts)+p)>random.choice([30,100,255]): break
        parts.append(p)
    s=''.join(parts) or wd(5)
print(s)
