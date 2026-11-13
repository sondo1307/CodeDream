import json,random,subprocess,os
random.seed(6*7+1)
R=random.randint
D=os.path.dirname(os.path.abspath(__file__))+'/..'
T=["%d\n"%x for x in [1,2,5,6,7,1000,4,10,100,999,3,50,500,8,250]]
assert len(T)==15,len(T)
out=[]
for i in T:
    o=subprocess.run(['python3',D+'/loigiai/PNTAXI.py'],input=i,capture_output=True,text=True).stdout
    out.append([i,o])
json.dump(out,open(D+'/test-sinh/PNTAXI.json','w'),indent=1,ensure_ascii=False)
print('PNTAXI',len(out),[o.strip() for _,o in out])
