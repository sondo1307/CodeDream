import json,random,subprocess,os
random.seed(7*7+1)
R=random.randint
D=os.path.dirname(os.path.abspath(__file__))+'/..'
T=["%d\n"%x for x in [1,47,48,49,50,52,53,57,58,99,100,38,73,84,96]]
assert len(T)==15,len(T)
out=[]
for i in T:
    o=subprocess.run(['python3',D+'/loigiai/PNSCORE.py'],input=i,capture_output=True,text=True).stdout
    out.append([i,o])
json.dump(out,open(D+'/test-sinh/PNSCORE.json','w'),indent=1,ensure_ascii=False)
print('PNSCORE',len(out),[o.strip() for _,o in out])
