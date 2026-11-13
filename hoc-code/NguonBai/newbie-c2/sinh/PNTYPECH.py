import json,random,subprocess,os
random.seed(8*7+1)
R=random.randint
D=os.path.dirname(os.path.abspath(__file__))+'/..'
T=[c+"\n" for c in "aZzA09#@[`{/:~m"[:15]]
assert len(T)==15,len(T)
out=[]
for i in T:
    o=subprocess.run(['python3',D+'/loigiai/PNTYPECH.py'],input=i,capture_output=True,text=True).stdout
    out.append([i,o])
json.dump(out,open(D+'/test-sinh/PNTYPECH.json','w'),indent=1,ensure_ascii=False)
print('PNTYPECH',len(out),[o.strip() for _,o in out])
