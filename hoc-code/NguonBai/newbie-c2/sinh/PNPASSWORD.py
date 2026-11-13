import json,random,subprocess,os
random.seed(10*7+1)
R=random.randint
D=os.path.dirname(os.path.abspath(__file__))+'/..'
T=[u+"\n"+p+"\n" for u,p in [("blue","bluegreen"),("blue","blue"),("green","bluegreen"),("Blue","bluegreen"),("blue","Bluegreen"),("blue","bluegreen1"),("blue","bluegree"),("bluegreen","blue"),("blu","bluegreen"),("blue1","bluegreen"),("BLUE","BLUEGREEN"),("admin","123456"),("blue","123"),("x","x"),("blue","green")]]
assert len(T)==15,len(T)
out=[]
for i in T:
    o=subprocess.run(['python3',D+'/loigiai/PNPASSWORD.py'],input=i,capture_output=True,text=True).stdout
    out.append([i,o])
json.dump(out,open(D+'/test-sinh/PNPASSWORD.json','w'),indent=1,ensure_ascii=False)
print('PNPASSWORD',len(out),[o.strip() for _,o in out])
