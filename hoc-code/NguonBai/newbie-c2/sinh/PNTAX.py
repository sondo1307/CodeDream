import json,random,subprocess,os
random.seed(5*7+1)
R=random.randint
D=os.path.dirname(os.path.abspath(__file__))+'/..'
T=["%d %d\n"%p for p in [(0,0),(0,100),(11,0),(16,0),(21,0),(29,0),(43,0),(63,0),(91,0),(92,0),(50,2),(20,1),(10**12,0),(10**12,100),(100,5)]]
assert len(T)==15,len(T)
out=[]
for i in T:
    o=subprocess.run(['python3',D+'/loigiai/PNTAX.py'],input=i,capture_output=True,text=True).stdout
    out.append([i,o])
json.dump(out,open(D+'/test-sinh/PNTAX.json','w'),indent=1,ensure_ascii=False)
print('PNTAX',len(out),[o.strip() for _,o in out])
