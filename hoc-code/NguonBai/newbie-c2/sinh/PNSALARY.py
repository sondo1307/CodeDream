import json,random,subprocess,os
random.seed(8*7+1)
R=random.randint
D=os.path.dirname(os.path.abspath(__file__))+'/..'
T=["%d\n%d %d %d\n"%p for p in [(2,150,3,85),(1,170,6,92),(1,160,0,69),(1,161,1,70),(1,300,40,100),(1,1,5,89),(1,200,0,90),(2,300,6,100),(2,1,0,1),(2,100,1,70),(3,300,40,100),(3,100,0,69),(3,50,10,75),(1,159,5,90),(2,160,5,89)]]
assert len(T)==15,len(T)
out=[]
for i in T:
    o=subprocess.run(['python3',D+'/loigiai/PNSALARY.py'],input=i,capture_output=True,text=True).stdout
    out.append([i,o])
json.dump(out,open(D+'/test-sinh/PNSALARY.json','w'),indent=1,ensure_ascii=False)
print('PNSALARY',len(out),[o.strip() for _,o in out])
